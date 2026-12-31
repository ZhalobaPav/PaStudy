using System.Collections.Immutable;
using PaStudy.Core.Helpers.DTOs.Group;

namespace PaStudy.Core.Interfaces.Repository;

public interface IGroupRepository
{
    Task<ImmutableArray<GroupDto>> GetGroupsAsync(CancellationToken cancellationToken);
}
