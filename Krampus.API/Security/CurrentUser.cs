using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using System.Security.Claims;

namespace Krampus.API.Security
{
    public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
    {
            private ClaimsPrincipal Principal =>
                accessor.HttpContext?.User ?? throw new UnauthorizedException();

            public Guid UserId =>
                Guid.TryParse(Principal.FindFirst("sub")?.Value, out var id)
                    ? id
                    : throw new UnauthorizedException();

            public string Email =>
                Principal.FindFirst("email")?.Value ?? throw new UnauthorizedException();

            public string Role =>
                Principal.FindFirst("role")?.Value ?? throw new UnauthorizedException();
        }
}