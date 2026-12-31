using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.ConnectionEntities;
using PaStudy.Core.Helpers.DTOs.Enrollment;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Data;

namespace PaStudy.Infrastructure.Repositories;

public class EnrollmentRepository: IEnrollmentRepository
{
    private readonly PaStudyDbContext _dbContext;

    public EnrollmentRepository(PaStudyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> IsEnrolledAsync(string userId, int courseId, CancellationToken ct = default)
    {
        return await _dbContext.Set<Enrollment>()
            .AnyAsync(e => e.CourseId == courseId && e.Student.UserId == userId, ct);
    }

    public async Task<List<int>> GetEnrolledStudentIdsAsync(int courseId, IReadOnlyCollection<int> studentIds, CancellationToken ct = default)
    {
        return await _dbContext.Set<Enrollment>()
            .Where(e => e.CourseId == courseId && studentIds.Contains(e.StudentId))
            .Select(e => e.StudentId)
            .ToListAsync(ct);
    }

    public async Task AddAsync(int courseId, IReadOnlyCollection<int> studentIds, string createdBy, CancellationToken ct = default)
    {
        _dbContext.Set<Enrollment>().AddRange(studentIds.Select(studentId => new Enrollment
        {
            CourseId = courseId,
            StudentId = studentId,
            Status = EnrollmentStatus.Active,
            Progress = 0,
            Created = DateTime.UtcNow,
            CreatedBy = createdBy
        }));
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<List<TeacherGradebookDto>> GetCourseGradebookAsync(int courseId, CancellationToken cancellationToken)
    {
        return await _dbContext.Set<Enrollment>()
            .Where(e => e.CourseId == courseId)
            .OrderBy(e => e.Student.LastName)
            .ThenBy(e => e.Student.FirstName)
            .Select(e => new TeacherGradebookDto
            {
                EnrollmentId = e.Id,
                StudentId = e.StudentId,
                StudentFullName = $"{e.Student.LastName} {e.Student.FirstName} {e.Student.MiddleName}".Trim(),
                GroupName = e.Student.Group != null ? e.Student.Group.GroupNumber : "Без групи",
                FinalGrade = e.FinalGrade,
                Progress = e.Progress,
                Status = e.Status.ToString(),
                EnrolledAt = e.Created.UtcDateTime
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
