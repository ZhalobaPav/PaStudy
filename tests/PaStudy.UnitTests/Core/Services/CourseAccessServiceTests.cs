using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Services;

namespace PaStudy.UnitTests.Core.Services;

public class CourseAccessServiceTests
{
    private readonly ICourseRepository _courses = Substitute.For<ICourseRepository>();
    private readonly CourseAccessService _service;

    public CourseAccessServiceTests()
    {
        _service = new CourseAccessService(_courses, Substitute.For<ITeacherRepository>(), Substitute.For<IEnrollmentRepository>());
    }

    [Fact]
    public async Task EnsureTeachesAsync_TeacherOfAnotherCourse_ThrowsForbidden()
    {
        _courses.ExistsAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.EnsureTeachesAsync("user", 1, TestContext.Current.CancellationToken));
    }
}
