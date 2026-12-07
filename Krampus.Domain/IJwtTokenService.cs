using Krampus.Domain.Dto;
using Krampus.Domain.Entities;

namespace Krampus.Domain;

public interface IJwtTokenService
{
    LoginResult CreateAccessToken(User user);
}
