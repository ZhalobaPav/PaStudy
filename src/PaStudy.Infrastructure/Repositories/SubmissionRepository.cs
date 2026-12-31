using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Entities.Assignments.Submission;
using PaStudy.Core.Entities.ConnectionEntities;
using PaStudy.Core.Entities.Notification;
using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;
using PaStudy.Core.Helpers.DTOs.Attachment;
using PaStudy.Core.Helpers.DTOs.Notification;
using PaStudy.Core.Helpers.DTOs.Submission;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Helpers.Extensions.MapperHelpers;
using PaStudy.Core.Helpers.FilterObjects.Submissions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Data;
using PaStudy.Infrastructure.Extensions;
using PaStudy.Infrastructure.Models;
using System.Collections.Immutable;
using System.Security.Claims;

namespace PaStudy.Infrastructure.Repositories;

// ARCH-DEVIATION AD-15: repositories must not depend on other repositories.
public class SubmissionRepository: ISubmissionRepository
{
    private readonly PaStudyDbContext _dbContext;
    private readonly ITeacherRepository _teacherRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public SubmissionRepository(
        PaStudyDbContext dbContext, 
        ITeacherRepository teacherRepository, 
        INotificationRepository notificationRepository,
        UserManager<ApplicationUser> userManager
        )
    {
        _dbContext = dbContext;
        _teacherRepository = teacherRepository;
        _notificationRepository = notificationRepository;
        _userManager = userManager;
    }
    public async Task<ImmutableArray<SubmissionListItemDto>> GetSubmissionsByAssignmentIdAsync(
    SubmissionFilter filter,
    CancellationToken cancellationToken)
    {
        int pageNumber = filter.PageNumber ?? 1;
        int pageSize = filter.PageSize ?? 10;

        var assignmentInfo = await _dbContext.Set<Assignment>()
            .AsNoTracking()
            .Where(a => a.Id == filter.AssignmentId)
            .Select(a => new { a.AssignmentType })
            .FirstOrDefaultAsync(cancellationToken);

        if (assignmentInfo == null)
        {
            throw new NotFoundException($"Завдання з ID {filter.AssignmentId} не знайдено.");
        }

        if (assignmentInfo.AssignmentType == AssignmentType.Quiz)
        {
            return await _dbContext.Set<QuizAttempt>()
                .AsNoTracking()
                .Where(qa => qa.QuizId == filter.AssignmentId)
                .Join(_dbContext.Set<Student>().AsNoTracking(), q => q.UserId, student => student.UserId, (attempt, student) => new { attempt, student })
                .Select(qa => new SubmissionListItemDto
                {
                    Id = qa.attempt.Id, 
                    StudentId = null,
                    StudentFullName = qa.student.LastName.Trim() + " " + qa.student.FirstName.Trim() + " " + qa.student.MiddleName.Trim(),
                    SubmittedAt = qa.attempt.SubmittedAt ?? qa.attempt.StartedAt,
                    Grade = qa.attempt.TotalScore,
                    Status = SubmissionStatus.Graded,
                })
                .OrderByDescending(s => s.SubmittedAt)
                .ThenBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToImmutableArrayAsync(cancellationToken);
        }

        return await _dbContext.Set<Submission>()
            .AsNoTracking()
            .Where(s => s.AssignmentId == filter.AssignmentId)
            .Select(s => new SubmissionListItemDto
            {
                Id = s.Id,
                StudentId = s.StudentId,
                StudentFullName = (s.Student.LastName + " " + s.Student.FirstName + " " + s.Student.MiddleName).Trim(),
                SubmittedAt = s.SubmittedAt,
                Grade = s.Grade,
                Status = s.Status
            })
            .OrderByDescending(s => s.SubmittedAt)
            .ThenBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToImmutableArrayAsync(cancellationToken);
    }

    // ARCH-DEVIATION AD-10: access checks, grading and progress rules belong in Core services.
    public async Task<TaskSubmissionDto> GradeSubmissionAsync(GradeSubmissionDto dto, ClaimsPrincipal user)
    {
        var submission = await _dbContext.Set<Submission>()
        .Include(s => s.Assignment)
            .ThenInclude(a => a.Section)
                .ThenInclude(sec => sec.Course)
        .Include(s => s.Student)
        .FirstOrDefaultAsync(s => s.Id == dto.SubmissionId);
        if (submission == null)
        {
            throw new NotFoundException($"Submission with id {dto.SubmissionId} not found");
        }
        var courseId = submission.Assignment.Section.CourseId;
        var courseTitle = submission.Assignment.Section.Course.Title;
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)){
            throw new UnauthorizedAccessException("User must be authenticated to grade submissions");
        }
        var canManage = await _teacherRepository.CanUserManageCourse(user, courseId);

        if (!canManage)
        {
            throw new ForbiddenException("You do not have permission to grade this submission");
        }

        if (dto.Grade < 0 || dto.Grade > submission.Assignment.MaxPoints)
            throw new BadRequestException($"Grade must be between 0 and {submission.Assignment.MaxPoints}");

        submission.Grade = dto.Grade;
        submission.TeacherFeedback = dto.TeacherFeedback;
        submission.GradedAt = DateTime.UtcNow;
        submission.Status = SubmissionStatus.Graded;
        await _dbContext.SaveChangesAsync();
        await UpdateCourseProgress(submission.StudentId, courseId);
        await _notificationRepository.AddNotificationAsync(new CreateNotificationDto
        {
            Title = "Роботу оцінено! 📝",
            Message = $"Вашу роботу з завдання \"{submission.Assignment.Title}\" було оцінено.",
            Type = NotificationType.GradeReceived,
            RecipientUserId = submission.Student.UserId,
            CourseId = courseId,
            ClickActionUrl = $"/courses/course-details/{courseId}"
        });
        return SubmissionMapping.MapToTaskDto(submission, user);
    }

    // ARCH-DEVIATION AD-10: access checks, grading and progress rules belong in Core services.
    public async Task UpdateCourseProgress(int studentId, int courseId)
    {
        if (courseId == 0) return;

        var enrollment = await _dbContext.Set<Enrollment>()
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (enrollment == null) return;

        var student = await _dbContext.Set<Student>().FindAsync(studentId);
        if (student == null) return;
        string userId = student.UserId;

        var totalAssignmentsCount = await _dbContext.Set<Assignment>()
            .Where(a => a.Section.CourseId == courseId)
            .CountAsync();

        var taskGrades = await _dbContext.Set<Submission>()
            .Where(s => s.StudentId == studentId &&
                        s.Assignment.Section.CourseId == courseId &&
                        s.Status == SubmissionStatus.Graded)
            .Select(s => s.Grade)
            .ToListAsync();

        int completedTasksCount = taskGrades.Count;
        decimal tasksTotalPoints = taskGrades.Sum(g => g ?? 0);

        var quizAttempts = await _dbContext.Set<QuizAttempt>()
            .Where(a => a.UserId == userId &&
                        a.Quiz.Section.CourseId == courseId &&
                        a.Status == QuizAttemptStatus.Completed)
            .GroupBy(a => a.QuizId)
            .Select(group => group.Max(a => a.TotalScore ?? 0))
            .ToListAsync();

        int completedQuizzesCount = quizAttempts.Count;
        decimal quizzesTotalPoints = quizAttempts.Sum();

        if (totalAssignmentsCount > 0)
        {
            int totalCompletedActivities = completedTasksCount + completedQuizzesCount;

            enrollment.Progress = (double)totalCompletedActivities / totalAssignmentsCount * 100;
            enrollment.FinalGrade = tasksTotalPoints + quizzesTotalPoints;

            if (enrollment.Progress >= 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
        }

        _dbContext.Set<Enrollment>().Update(enrollment);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<TaskSubmissionDto> GetSubmissionByIdAsync(int id, CancellationToken ct = default)
    {
        var query = from s in _dbContext.Set<Submission>()
                    join u in _dbContext.Users on s.Student.UserId equals u.Id
                    where s.Id == id
                    select new TaskSubmissionDto
                    {
                        Id = s.Id,
                        SubmittedAt = s.SubmittedAt,
                        StudentNotes = ((TaskSubmission)s).StudentNotes,
                        Attachments = ((TaskSubmission)s).Attachments.Select(a => new AttachmentDto
                        {
                            ContentType = a.ContentType,
                            FileName = a.FileName,
                            FileUrl = a.FileUrl,
                        }).ToList(),
                        Grade = s.Grade,
                        TeacherFeedback = s.TeacherFeedback,
                        Status = s.Status,
                        StudentInfo = new StudentInfo(
                            (s.Student.LastName + " " + s.Student.FirstName + " " + s.Student.MiddleName).Trim(),
                            u.Email
                        ), 
                        AssignmentInfo = new AssignmentInfo(
                            s.Assignment.Title,
                            s.Assignment.Description,
                            s.Assignment.DueDate,
                            s.Assignment.MaxPoints
                        ),
                    };

        var result = await query.AsNoTracking().FirstOrDefaultAsync(ct);

        if (result == null)
        {
            throw new NotFoundException($"Submission with id {id} not found");
        }

        return result;
    }
    public async Task<int?> GetCourseIdAsync(int submissionId, CancellationToken ct = default)
    {
        return await _dbContext.Set<Submission>()
            .AsNoTracking()
            .Where(s => s.Id == submissionId)
            .Select(s => (int?)s.Assignment.Section.CourseId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task CreateSubmission(Submission submission)
    {
        if(submission == null)
        {
            throw new ArgumentNullException(nameof(submission));
        }

        await _dbContext.Set<Submission>().AddAsync(submission);
        await _dbContext.SaveChangesAsync();
    }
}
