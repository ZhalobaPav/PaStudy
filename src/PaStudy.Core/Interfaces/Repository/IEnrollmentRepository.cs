using PaStudy.Core.Helpers.DTOs.Enrollment;

namespace PaStudy.Core.Interfaces.Repository;

public interface IEnrollmentRepository
{
    Task<bool> IsEnrolledAsync(string userId, int courseId, CancellationToken ct = default);
    Task<List<int>> GetEnrolledStudentIdsAsync(int courseId, IReadOnlyCollection<int> studentIds, CancellationToken ct = default);
    Task AddAsync(int courseId, IReadOnlyCollection<int> studentIds, string createdBy, CancellationToken ct = default);
    Task<List<TeacherGradebookDto>> GetCourseGradebookAsync(int courseId, CancellationToken cancellationToken);
}
