using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Entities.ConnectionEntities;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Models;
using PaStudy.Infrastructure.Repositories;

namespace PaStudy.UnitTests.Infrastructure.Repositories;

public class SubmissionRepositoryProgressTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task UpdateCourseProgress_SeveralAttemptsOfOneQuiz_CountsOnlyTheBest()
    {
        int studentId, courseId;
        await using (var context = _database.CreateContext())
        {
            var user = new ApplicationUser { UserName = "student" };
            var student = new Student
            {
                UserId = user.Id,
                FirstName = "Ada",
                LastName = "Lovelace",
                MiddleName = "",
                Group = new Group { GroupNumber = "T-1", InstitutionNumber = "1", Faculty = "F", Speciality = "S" }
            };
            var quiz = new QuizAssignment { Title = "Quiz", AssignmentType = AssignmentType.Quiz, MaxPoints = 10, TimeLimitMinutes = 10 };
            var course = new Course { Title = "Course", Description = "", Sections = [new Section { Title = "Section", Assignments = [quiz] }] };
            context.AddRange(user, student, course, new Enrollment { Student = student, Course = course, CreatedBy = user.Id });
            context.AddRange(
                new QuizAttempt { Quiz = quiz, UserId = user.Id, Status = QuizAttemptStatus.Completed, TotalScore = 4 },
                new QuizAttempt { Quiz = quiz, UserId = user.Id, Status = QuizAttemptStatus.Completed, TotalScore = 7.5m });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            (studentId, courseId) = (student.Id, course.Id);
        }

        await using (var context = _database.CreateContext())
        {
            var repository = new SubmissionRepository(context, Substitute.For<ITeacherRepository>(), Substitute.For<INotificationRepository>(), null!);
            await repository.UpdateCourseProgress(studentId, courseId);
        }

        await using var check = _database.CreateContext();
        var enrollment = await check.Set<Enrollment>().SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(7.5m, enrollment.FinalGrade);
        Assert.Equal(100, enrollment.Progress);
        Assert.Equal(EnrollmentStatus.Completed, enrollment.Status);
    }
}
