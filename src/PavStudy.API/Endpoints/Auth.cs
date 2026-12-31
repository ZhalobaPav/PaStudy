using Microsoft.AspNetCore.Identity;
using PaStudy.Core.Helpers.DTOs.Identity;
using PaStudy.Core.Helpers.DTOs.Users;
using PaStudy.Core.Helpers.StaticData;
using PaStudy.Infrastructure.ConfigureDependencies;
using PaStudy.Infrastructure.Models;
using PaStudy.Infrastructure.Services;
using PavStudy.API.Extensions;

namespace PavStudy.API.Endpoints;

// ARCH-DEVIATION AD-06: should be used through an IIdentityService interface declared in Core.
public class Auth : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);

        group
            .MapPost(Login, "login")
            .MapPost(Register, "register")
            .MapPost(GoogleLogin, "google-login");

        // Only teachers may create accounts in bulk (including other teachers).
        group.MapGroup("")
            .RequireAuthorization(policy => policy.RequireRole(BaseConsts.TeacherRole))
            .MapPost(BulkRegister, "bulk-register");
    }


    // ARCH-DEVIATION AD-17: failures should be domain exceptions, not a result object.
    public async Task<IResult> Login(LoginUserDto model, IdentityService identityService)
    {
        var result = await identityService.LoginAsync(model);

        if (result == null)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(result);
    }

    public async Task<IResult> GoogleLogin(GoogleLoginDto model, IdentityService identityService)
    {
        var result = await identityService.GoogleLoginAsync(model);
        if (!result.Succeeded)
        {
            return Results.Unauthorized();
        }
        return Results.Ok(result);
    }

    // ARCH-DEVIATION AD-07: business logic belongs in a Core service.
    public async Task<IResult> Register(CreateUserDto model, IdentityService identityService)
    {
        // Public self-registration must never grant elevated roles: ignore the client-supplied role.
        model.Role = UserRole.Student;

        var result = await identityService.RegisterUserAsync(model);

        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }

        return Results.Ok("User registered successfully.");
    }

    // ARCH-DEVIATION AD-07: business logic belongs in a Core service.
    public async Task<IResult> BulkRegister(List<CreateUserDto> models, IdentityService identityService)
    {
        if (models == null || !models.Any())
        {
            return Results.BadRequest("The user list cannot be empty.");
        }

        var successCount = 0;
        var errors = new List<object>();

        foreach (var model in models)
        {
            var result = await identityService.RegisterUserAsync(model);

            if (result.Succeeded)
            {
                successCount++;
            }
            else
            {
                errors.Add(new
                {
                    Email = model.Email,
                    Reasons = result.Errors.Select(e => e.Description).ToList()
                });
            }
        }

        return Results.Ok(new
        {
            Message = $"Bulk registration completed. Successfully registered: {successCount}/{models.Count}",
            FailedUsers = errors
        });
    }
}
