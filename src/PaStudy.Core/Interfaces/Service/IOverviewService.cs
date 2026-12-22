using PaStudy.Core.Helpers.DTOs.Profile;
using PaStudy.Core.Helpers.FilterObjects.CourseFilters;
using System.Security.Claims;

namespace PaStudy.Core.Interfaces.Service;

// ARCH-DEVIATION AD-03: ClaimsPrincipal must not leave the API layer; pass userId instead.
public interface IOverviewService
{
    Task<BaseProfileDto> GetProfileInfo(CourseFilter courseFilter, ClaimsPrincipal user, CancellationToken cancellationToken);
}
