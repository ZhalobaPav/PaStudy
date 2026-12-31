using System.Collections.Immutable;
using System.Security.Claims;
using PaStudy.Core.Entities.Assignments.Submission;
using PaStudy.Core.Helpers.DTOs.Submission;
using PaStudy.Core.Helpers.FilterObjects.Submissions;

namespace PaStudy.Core.Interfaces.Repository;

// ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
public interface ISubmissionRepository
{
    Task CreateSubmission(Submission submission);
    Task<ImmutableArray<SubmissionListItemDto>> GetSubmissionsByAssignmentIdAsync(SubmissionFilter filter, CancellationToken cancellationToken);
    Task<TaskSubmissionDto> GetSubmissionByIdAsync(int id, CancellationToken ct = default);
    Task<int?> GetCourseIdAsync(int submissionId, CancellationToken ct = default);
    Task<TaskSubmissionDto> GradeSubmissionAsync(GradeSubmissionDto dto, ClaimsPrincipal user);
    Task UpdateCourseProgress(int studentId, int courseId);
}
