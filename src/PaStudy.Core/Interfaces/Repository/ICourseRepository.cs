using PaStudy.Core.Entities;
using PaStudy.Core.Helpers.DTOs.Category;
using PaStudy.Core.Helpers.DTOs.Course;
using PaStudy.Core.Helpers.DTOs.Course.Note;
using PaStudy.Core.Helpers.FilterObjects;
using PaStudy.Core.Helpers.FilterObjects.CourseFilters;
using System.Collections.Immutable;
using System.Security.Claims;

namespace PaStudy.Core.Interfaces.Repository
{
    // ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
    public interface ICourseRepository
    {
        Task<ImmutableArray<CourseDto>> GetCourses(CancellationToken cancellationToken, CourseFilter courseFilter, ClaimsPrincipal user);
        Task<CourseDto> GetCourseByIdAsync(int id, CancellationToken cancellationToken, ClaimsPrincipal user);
        Task<ImmutableArray<NoteDto>> GetNotesAsync(int courseId, CancellationToken cancellationToken, ClaimsPrincipal user, BaseFilterRequest filter);
        Task<bool> ExistsAsync(int courseId, CancellationToken ct = default);
        Task<CourseResponseDto> CreateAsync(CreateCourseDto dto, int teacherId, CancellationToken ct = default);
        Task<ImmutableArray<CategoryBriefDto>> GetCategoryBriefInfo(CancellationToken ct);
        Task<List<int>> GetUserCourseIdsAsync(string userId);
        Task UpdateAsync(UpdateCourseDto dto, CancellationToken ct = default);
    }
}
