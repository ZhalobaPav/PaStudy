using Microsoft.AspNetCore.Http;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Helpers.DTOs.Assignment;
using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;
using PaStudy.Core.Helpers.DTOs.Attachment;
using PaStudy.Core.Helpers.DTOs.Section;
using System.Collections.Immutable;
using System.Security.Claims;

namespace PaStudy.Core.Interfaces.Repository;

// ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
public interface IAssignmentRepository
{
    Task<ImmutableArray<AssignmentDto>> GetAssignmentsAsync(int courseId, CancellationToken cancellationToken);
    Task<AssignmentDto> GetAssignmentByIdAsync(int assignmentId, string userId, CancellationToken cancellationToken);
    Task<ImmutableArray<SectionDto>> GetSectionsAsync(int courseId, CancellationToken cancellationToken, ClaimsPrincipal user);
    Task<Assignment> CreateAsync(Assignment assignment, CancellationToken ct = default);
    Task<Section> CreateSectionAsync(Section section, CancellationToken ct = default);
    Task<int?> GetCourseIdAsync(int assignmentId, CancellationToken ct = default);
    Task<int?> GetSectionCourseIdAsync(int sectionId, CancellationToken ct = default);
    Task AddAttachmentsToAssignment(ICollection<CreateAttachmentDto> createAttachmentDtoList, int assignmentId);
    Task<StudentQuizDto?> GetQuizForPassingAsync(int quizId, CancellationToken cancellation);
    // ARCH-DEVIATION AD-02: IFormFile is an ASP.NET type; Core should accept a Stream and metadata.
    Task<string> SaveFileAsync(IFormFile file);
    Task DeleteAssignmentAsync(int assignmentId, ClaimsPrincipal user);
}
