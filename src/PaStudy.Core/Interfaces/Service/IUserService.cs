using System.Collections.Immutable;
using PaStudy.Core.Helpers.DTOs.Users;
using PaStudy.Core.Helpers.FilterObjects.UserFilters;

namespace PaStudy.Core.Interfaces.Service;

public interface IUserService
{
    Task<ImmutableArray<UserProfileResponseDto>> GetUsers(UserFilter userFilter, string userId, CancellationToken cancellationToken);
}
