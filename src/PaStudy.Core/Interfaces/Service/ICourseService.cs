using PaStudy.Core.Helpers.DTOs.Course;

namespace PaStudy.Core.Interfaces.Service;

public interface ICourseService
{
    Task<CourseResponseDto> CreateAsync(CreateCourseDto dto, string userId, CancellationToken ct = default);
    Task<BulkCreateCoursesResult> BulkCreateAsync(List<CreateCourseDto> dtos, string userId, CancellationToken ct = default);
    Task UpdateAsync(UpdateCourseDto dto, string userId, CancellationToken ct = default);
}
