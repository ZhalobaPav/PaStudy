using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Helpers.DTOs.Assignment;
using PaStudy.Core.Helpers.DTOs.Attachment;
using PaStudy.Core.Helpers.DTOs.Reponses;
using PaStudy.Core.Helpers.DTOs.Section;

namespace PaStudy.Core.Interfaces.Service;

// ARCH-DEVIATION AD-08: exposes EF entities; return DTOs.
public interface IAssignmentService
{
    Task<AssignmentDto> GetByIdAsync(int assignmentId, string userId, CancellationToken ct = default);
    Task<BaseResponse<Assignment>> CreateAssignmentAsync(CreateAssignmentDto dto, string userId);
    Task<BaseResponse<Section>> CreateSectionAsync(CreateSectionDto dto, string userId);
    Task<BaseResponse<List<Section>>> BulkCreateSectionsAsync(BulkCreateSectionDto dto, string userId);
}
