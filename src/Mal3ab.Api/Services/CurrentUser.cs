using System.Security.Claims;
using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;

namespace Mal3ab.Api.Services;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid UserId =>
        Guid.TryParse(Principal?.FindFirstValue("sub"), out var id)
            ? id
            : throw new UnauthorizedException("User is not authenticated.");

    public string Role =>
        Principal?.FindFirstValue("role")
        ?? throw new UnauthorizedException("User is not authenticated.");
}
