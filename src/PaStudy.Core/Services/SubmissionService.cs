using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Entities.Assignments.Submission;
using PaStudy.Core.Helpers.DTOs.Submission;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Helpers.FilterObjects.CourseFilters;
using PaStudy.Core.Helpers.FilterObjects.Submissions;
using PaStudy.Core.Interfaces.Factories;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;
using System.Collections.Immutable;
using System.Linq;

namespace PaStudy.Core.Services;

public class SubmissionService : ISubmissionService
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IQuizSubmissionService _quizSubmissionService;
    private readonly IStudentRepository _studentRepository;
    private readonly IAttachmentFactory _attachmentFactory;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly ICourseAccessService _courseAccess;

    public SubmissionService(
        ISubmissionRepository submissionRepository,
        IQuizSubmissionService quizSubmissionService, 
        IStudentRepository studentRepository,
        IAttachmentFactory attachmentFactory,
        IAssignmentRepository assignmentRepository,
        ICourseAccessService courseAccess)
    {
        _submissionRepository = submissionRepository;
        _quizSubmissionService = quizSubmissionService;
        _studentRepository = studentRepository;
        _attachmentFactory = attachmentFactory;
        _assignmentRepository = assignmentRepository;
        _courseAccess = courseAccess;
    }

    public async Task<ImmutableArray<SubmissionListItemDto>> GetByAssignmentAsync(SubmissionFilter filter, string userId, CancellationToken ct = default)
    {
        var courseId = await _assignmentRepository.GetCourseIdAsync(filter.AssignmentId, ct)
            ?? throw new NotFoundException("Завдання не знайдено.");

        await _courseAccess.EnsureTeachesAsync(userId, courseId, ct);
        return await _submissionRepository.GetSubmissionsByAssignmentIdAsync(filter, ct);
    }

    public async Task<TaskSubmissionDto> GetByIdAsync(int submissionId, string userId, CancellationToken ct = default)
    {
        var courseId = await _submissionRepository.GetCourseIdAsync(submissionId, ct)
            ?? throw new NotFoundException("Роботу не знайдено.");

        await _courseAccess.EnsureTeachesAsync(userId, courseId, ct);
        return await _submissionRepository.GetSubmissionByIdAsync(submissionId, ct);
    }
    public async Task CreateSubmission(CreateSubmissionDto submissionDto, string userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student == null)
            throw new ForbiddenException("Здавати роботи може лише студент.");

        var courseId = await _assignmentRepository.GetCourseIdAsync(submissionDto.AssignmentId)
            ?? throw new NotFoundException("Завдання не знайдено.");
        await _courseAccess.EnsureEnrolledAsync(userId, courseId);

        Submission submission;

        switch (submissionDto.AssignmentType)
        {
            case AssignmentType.Task:
                submission = CreateTaskSubmission(submissionDto);
                break;

            case AssignmentType.Quiz:
                if (submissionDto.QuizSubmission == null)
                    throw new BadRequestException("Quiz submission details are required.");

                submission = await _quizSubmissionService.ProcessSubmissionAsync(submissionDto);
                break;

            default:
                throw new NotSupportedException("Unsupported assignment type.");
        }

        InitializeBaseSubmissionFields(submission, submissionDto, student.Id);

        await _submissionRepository.CreateSubmission(submission);
    }

    private void InitializeBaseSubmissionFields(Submission submission, CreateSubmissionDto dto, int studentId)
    {
        submission.StudentId = studentId;
        submission.AssignmentId = dto.AssignmentId;
        submission.Status = SubmissionStatus.Submitted;
        submission.SubmittedAt = DateTime.UtcNow;

        submission.TeacherFeedback = null;
    }

    private TaskSubmission CreateTaskSubmission(CreateSubmissionDto dto)
    {
        return new TaskSubmission
        {
            StudentNotes = dto.TaskSubmission?.StudentNotes ?? string.Empty,
            Attachments = dto.TaskSubmission?.Attachments.Select(s => _attachmentFactory.CreateAttachment(s)).ToList()
                          ?? new List<Entities.Attachments.Attachment>()
        };
    }
}
