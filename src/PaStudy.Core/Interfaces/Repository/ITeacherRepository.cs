using System.Collections.Immutable;
using System.Security.Claims;
using PaStudy.Core.Entities;
using PaStudy.Core.Helpers.DTOs.Teacher;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;

namespace PaStudy.Core.Interfaces.Repository;

// ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
public interface ITeacherRepository
{
    Task<Teacher> CreateTeacherAsync(CreateTeacherDto teacherDto);
    Task<ImmutableArray<TeacherDto>> GetTeachersAsync(UserFilter userFilter, int skip, int take, CancellationToken cancellationToken);
    Task<Teacher?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<List<int>> GetExistingIdsAsync(IReadOnlyCollection<int> teacherIds, CancellationToken ct = default);
    Task<bool> TeachesCourseAsync(string userId, int courseId, CancellationToken ct = default);
    Task<bool> CanTeacherManageCourse(int teacherId, int courseId);
    Task<bool> CanUserManageCourse(ClaimsPrincipal user, int courseId);
    bool IsTeacher(ClaimsPrincipal user);
}
