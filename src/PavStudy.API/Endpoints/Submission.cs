using Microsoft.AspNetCore.Mvc;
using PaStudy.Core.Helpers.DTOs.Submission;
using PaStudy.Core.Helpers.FilterObjects.Submissions;
using PaStudy.Core.Helpers.StaticData;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;
using PaStudy.Infrastructure.Models;
using PavStudy.API.Extensions;
using System.Collections.Immutable;
using System.Security.Claims;

namespace PavStudy.API.Endpoints;

public class Submission : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this).RequireAuthorization();

        group.MapPost(SubmitAssignment);
        group.MapGroup("")
            .RequireAuthorization(policy => policy.RequireRole(BaseConsts.TeacherRole))
            .MapGet(GetSubmissionsByAssignmentId)
            .MapGet(GetSubmissionById, "/{id}")
            .MapGet(GetStudentAwnsers, "quizAttempt/{attemptId}")
            .MapPut(GradeSubmissionTask);

        // Lets the caller submit on behalf of any user: never expose it outside local development.
        if (app.Environment.IsDevelopment())
        {
            group.MapPost(SubmitAssignmentDev, "dev-submit/{userId}");
        }
    }

    public async Task<IResult> SubmitAssignment(CreateSubmissionDto dto, ISubmissionService submissionService, ClaimsPrincipal user)
    {
        await submissionService.CreateSubmission(dto, user.GetUserId());
        return Results.Ok(new { message = "Submission created successfully" });
    }
    public async Task<IResult> GetSubmissionById(int id, ISubmissionService submissionService, ClaimsPrincipal user, CancellationToken ct)
    {
        return Results.Ok(await submissionService.GetByIdAsync(id, user.GetUserId(), ct));
    }
    public async Task<IResult> GetSubmissionsByAssignmentId([AsParameters] SubmissionFilter filter, ISubmissionService submissionService, ClaimsPrincipal user, CancellationToken ct)
    {
        return Results.Ok(await submissionService.GetByAssignmentAsync(filter, user.GetUserId(), ct));
    }

    public async Task<IResult> GetStudentAwnsers(int attemptId, ClaimsPrincipal user, IQuizAttemptService quizAttemptService, CancellationToken ct)
    {
        return Results.Ok(await quizAttemptService.GetForTeacherAsync(attemptId, user.GetUserId(), ct));
    }
    // ARCH-DEVIATION AD-05: has access checks or business rules; call a Core service instead of a repository.
    public async Task<IResult> GradeSubmissionTask(GradeSubmissionDto dto, ISubmissionRepository submissionRepository, ClaimsPrincipal user)
    {
        return Results.Ok(await submissionRepository.GradeSubmissionAsync(dto, user));
    }

    public static async Task<IResult> SubmitAssignmentDev(
        [FromBody] CreateSubmissionDto dto,
        [FromRoute] string userId, // Dev only: POST /api/Submission/dev-submit/{userId}
        ISubmissionService submissionService)
    {
        await submissionService.CreateSubmission(dto, userId);
        return Results.Ok(new { message = "Dev Submission created successfully" });
    }
}
