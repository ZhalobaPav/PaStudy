using Microsoft.AspNetCore.Builder;

namespace PaStudy.Infrastructure.Models;

// ARCH-DEVIATION AD-04: endpoint base class belongs in the API project.
public abstract class EndpointGroupBase
{
    public abstract void Map(WebApplication app);
}
