using PaStudy.Core.Helpers.DTOs.Submission;
using PaStudy.Core.Helpers.FilterObjects.Submissions;
using System.Collections.Immutable;

namespace PaStudy.Core.Interfaces.Service;

public interface ISubmissionService
{
    Task CreateSubmission(CreateSubmissionDto submissionDto, string userId);
    Task<ImmutableArray<SubmissionListItemDto>> GetByAssignmentAsync(SubmissionFilter filter, string userId, CancellationToken ct = default);
    Task<TaskSubmissionDto> GetByIdAsync(int submissionId, string userId, CancellationToken ct = default);
}
