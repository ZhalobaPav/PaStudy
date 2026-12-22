using PaStudy.Core.Helpers.DTOs.Enrollment;
using System.Security.Claims;

namespace PaStudy.Core.Interfaces.Repository;

// ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
public interface IEnrollmentRepository
{
    Task<bool> CreateEnrollmentAsync(int courseId, ClaimsPrincipal user, CancellationToken cancellationToken);
    Task<List<TeacherGradebookDto>> GetCourseGradebookAsync(int courseId, CancellationToken cancellationToken);
    Task<BulkEnrollmentResult> BulkEnrollStudentsByEmailsAsync(
    int courseId,
    List<string> emails,
    ClaimsPrincipal user,
    CancellationToken cancellationToken);
}
