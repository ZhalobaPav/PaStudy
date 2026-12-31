namespace PaStudy.Core.Helpers.DTOs.Course;

public record BulkCreateCoursesResult(
    string Message,
    IReadOnlyList<CourseResponseDto> Courses,
    IReadOnlyList<FailedCourseDto> FailedCourses
);

public record FailedCourseDto(string Title, string Reason);
