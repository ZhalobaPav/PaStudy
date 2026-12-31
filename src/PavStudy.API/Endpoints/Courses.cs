using PaStudy.Core.Helpers.DTOs.Category;
using PaStudy.Core.Helpers.DTOs.Course;
using PaStudy.Core.Helpers.DTOs.Course.Note;
using PaStudy.Core.Helpers.DTOs.Enrollment;
using PaStudy.Core.Helpers.FilterObjects;
using PaStudy.Core.Helpers.FilterObjects.CourseFilters;
using PaStudy.Core.Helpers.StaticData;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Core.Interfaces.Service;
using PaStudy.Infrastructure.Models;
using PavStudy.API.Extensions;
using System.Collections.Immutable;
using System.Security.Claims;

namespace PavStudy.API.Endpoints;

public class Courses : EndpointGroupBase
{

    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this).RequireAuthorization();
        group
            .MapGet(GetCourses)
            .MapGet(GetCourseById, "{id}")
            .MapGet(GetCategories, "Categories");

        group.MapGroup("")
            .RequireAuthorization(policy => policy.RequireRole(BaseConsts.StudentRole))
            .MapGet(GetNotes, "{courseId}/notes")
            .MapPost(EnrollToCourse, "{id}/enroll");

        group.MapGroup("")
            .RequireAuthorization(policy => policy.RequireRole(BaseConsts.TeacherRole))
            .MapGet(GetStudentsGradebook, "{courseId}/gradebook")
            .MapPost(CreateCourseAsync)
            .MapPost(BulkCreateCoursesAsync, "bulk-create")
            .MapPut(UpdateCourse)
            .MapPost(BulkEnroll, "bulk-enroll");
    }

    public async Task<ImmutableArray<CourseDto>> GetCourses(CancellationToken cancellationToken, [AsParameters] CourseFilter courseFilter, ICourseRepository repository, ClaimsPrincipal user)
    {
        return await repository.GetCourses(cancellationToken, courseFilter, user);
    }

    public async Task<ImmutableArray<NoteDto>> GetNotes(CancellationToken cancellationToken, [AsParameters] BaseFilterRequest courseFilter, ICourseRepository repository, ClaimsPrincipal user, int courseId)
    {
        return await repository.GetNotesAsync(courseId, cancellationToken, user, courseFilter);
    }

    public async Task<IResult> GetStudentsGradebook(int courseId, CancellationToken ct, IEnrollmentService enrollmentService, ClaimsPrincipal user)
    {
        return Results.Ok(await enrollmentService.GetGradebookAsync(courseId, user.GetUserId(), ct));
    }

    public async Task<CourseDto> GetCourseById(int id, CancellationToken cancellationToken, ICourseRepository repository, ClaimsPrincipal user)
    {
        return await repository.GetCourseByIdAsync(id, cancellationToken, user);
    }


    public async Task<IResult> CreateCourseAsync(CreateCourseDto dto, CancellationToken cancellationToken, ICourseService courseService, ClaimsPrincipal user)
    {
        return Results.Ok(await courseService.CreateAsync(dto, user.GetUserId(), cancellationToken));
    }
    public async Task<IResult> BulkCreateCoursesAsync(List<CreateCourseDto> dtos, CancellationToken cancellationToken, ICourseService courseService, ClaimsPrincipal user)
    {
        return Results.Ok(await courseService.BulkCreateAsync(dtos, user.GetUserId(), cancellationToken));
    }

    public async Task<IResult> EnrollToCourse(int id, CancellationToken cancellationToken, IEnrollmentService enrollmentService, ClaimsPrincipal user)
    {
        await enrollmentService.EnrollAsync(id, user.GetUserId(), cancellationToken);
        return Results.Ok(new { message = "Ви успішно зараховані на курс" });
    }
    public async Task<IResult> UpdateCourse(UpdateCourseDto courseDto, CancellationToken ct, ICourseService courseService, ClaimsPrincipal user)
    {
        await courseService.UpdateAsync(courseDto, user.GetUserId(), ct);
        return Results.Ok();
    }
    public async Task<ImmutableArray<CategoryBriefDto>> GetCategories(CancellationToken cancellationToken, ICourseRepository repository)
    {
        return await repository.GetCategoryBriefInfo(cancellationToken);
    }
    public record BulkEnrollmentDto(int CourseId, List<string> Emails);

    public async Task<IResult> BulkEnroll(BulkEnrollmentDto dto, CancellationToken cancellationToken, IEnrollmentService enrollmentService, ClaimsPrincipal user)
    {
        return Results.Ok(await enrollmentService.BulkEnrollAsync(dto.CourseId, dto.Emails, user.GetUserId(), cancellationToken));
    }
}
