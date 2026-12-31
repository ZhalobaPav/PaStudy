using PaStudy.Core.Helpers.DTOs.Category;
using PaStudy.Core.Helpers.StaticData;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Models;
using PavStudy.API.Extensions;

namespace PavStudy.API.Endpoints;

public class Category : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this).RequireAuthorization();
        group.MapGet(GetAllCategories);
        group.MapGroup("")
            .RequireAuthorization(policy => policy.RequireRole(BaseConsts.TeacherRole))
            .MapPost(CreateCategory);
    }
    public async Task<IResult> GetAllCategories(CancellationToken ct, ICategoryRepository categoryRepository)
    {
        return Results.Ok(await categoryRepository.GetAllCategories(ct));
    }
    public async Task<IResult> CreateCategory(CreateCategoryDto categoryDto, CancellationToken ct, ICategoryRepository categoryRepository)
    {
        await categoryRepository.CreateCategoryAsync(categoryDto, ct);
        return Results.Ok();
    }
}
