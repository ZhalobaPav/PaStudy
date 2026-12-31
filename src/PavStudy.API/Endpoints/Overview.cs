using System.Security.Claims;
using PaStudy.Core.Helpers.FilterObjects.CourseFilters;
using PaStudy.Core.Interfaces.Service;
using PaStudy.Infrastructure.Models;
using PavStudy.API.Extensions;

namespace PavStudy.API.Endpoints;

public class Overview : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        app.MapGroup(this).RequireAuthorization().MapGet(GetProfileInfo);
    }

    public async Task<IResult> GetProfileInfo(CancellationToken cancellationToken, ClaimsPrincipal user, IOverviewService service, [AsParameters] CourseFilter courseFilter)
    {
        return Results.Ok(await service.GetProfileInfo(courseFilter, user, cancellationToken));
    }
}
