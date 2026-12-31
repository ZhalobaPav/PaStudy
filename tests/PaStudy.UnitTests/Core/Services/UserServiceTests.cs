using PaStudy.Core.Helpers.DTOs.Student;
using PaStudy.Core.Helpers.DTOs.Teacher;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Services;

namespace PaStudy.UnitTests.Core.Services;

public class UserServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetUsers_PageCrossesFromStudentsToTeachers_FillsThePageWithTeachers()
    {
        var students = Substitute.For<IStudentRepository>();
        var teachers = Substitute.For<ITeacherRepository>();
        var filter = new UserFilter { FilterUserProfile = FilterUserProfile.Both, PageNumber = 2, PageSize = 2 };
        students.GetStudentsAsync(filter, 2, 2, Ct).Returns([new StudentDto { LastName = "Third" }]);
        students.CountStudentsAsync(filter, Ct).Returns(3);
        teachers.GetTeachersAsync(filter, 0, 1, Ct).Returns([new TeacherDto { LastName = "Teacher" }]);

        var page = await new UserService(students, teachers).GetUsers(filter, "me", Ct);

        Assert.Equal(["Third", "Teacher"], page.Select(p => p.LastName));
    }
}
