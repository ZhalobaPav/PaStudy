using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities;
using PaStudy.Core.Entities.Assignments;
using PaStudy.Core.Entities.Assignments.Questions;
using PaStudy.Core.Helpers.DTOs.Assignment.Quiz;
using PaStudy.Core.Helpers.Enums;
using PaStudy.Infrastructure.Data;
using PaStudy.Infrastructure.Repositories;

namespace PaStudy.UnitTests.Infrastructure.Repositories;

public class QuizRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task StartAttempt_AttemptInProgress_ReturnsTheSameAttempt()
    {
        var quiz = await CreateQuizAsync();

        await using var context = _database.CreateContext();
        var repository = CreateRepository(context);
        var first = await repository.StartAttemptAsync(quiz.Id, "me");
        var second = await repository.StartAttemptAsync(quiz.Id, "me");

        Assert.Equal(first.AttemptId, second.AttemptId);
    }

    [Fact]
    public async Task SaveAnswer_QuestionAnsweredAgain_KeepsOneRowWithTheLatestChoice()
    {
        var quiz = await CreateQuizAsync();
        var question = (ChoiceQuestion)quiz.Questions.Single();

        await using var context = _database.CreateContext();
        var repository = CreateRepository(context);
        var attempt = await repository.StartAttemptAsync(quiz.Id, "me");
        foreach (var option in question.Options)
            await repository.SaveAnswerAsync(attempt.AttemptId, "me", new AttemptAnswerPatchDto(question.Id, null, [option.Id], null, null));

        await using var check = _database.CreateContext();
        var answer = await check.Set<QuizAttemptAnswer>().SingleAsync(Ct);
        Assert.Equal([question.Options.Last().Id], answer.SelectedOptionIds!);
    }

    private static QuizRepository CreateRepository(PaStudyDbContext context) => new(context, null!, null!);

    private async Task<QuizAssignment> CreateQuizAsync()
    {
        var quiz = new QuizAssignment
        {
            Title = "Quiz",
            AssignmentType = AssignmentType.Quiz,
            TimeLimitMinutes = 10,
            Questions = [new ChoiceQuestion { Text = "Q", Points = 1, Type = QuestionType.SingleChoice, Options = [new() { Text = "a" }, new() { Text = "b" }] }]
        };
        await using var context = _database.CreateContext();
        context.Add(new Course { Title = "Course", Description = "", Sections = [new Section { Title = "Section", Assignments = [quiz] }] });
        await context.SaveChangesAsync(Ct);
        return quiz;
    }
}
