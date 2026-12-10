using Krampus.Domain.Dto;
using Krampus.Domain.Entities;

namespace Krampus.Application.Contracts;

public interface IJwtTokenService
{
    LoginResult CreateAccessToken(User user);
}
