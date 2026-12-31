using PaStudy.Core.Helpers.DTOs.Enrollment;

namespace PaStudy.Core.Interfaces.Service;

public interface IEnrollmentService
{
    Task EnrollAsync(int courseId, string userId, CancellationToken ct = default);
    Task<BulkEnrollmentResult> BulkEnrollAsync(int courseId, List<string> emails, string userId, CancellationToken ct = default);
    Task<List<TeacherGradebookDto>> GetGradebookAsync(int courseId, string userId, CancellationToken ct = default);
}
