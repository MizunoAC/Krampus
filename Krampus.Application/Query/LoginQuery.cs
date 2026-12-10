using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Repository;

namespace Krampus.Application.Query;

public class LoginQuery(UserLoginDto userLoginDto) : IQuery<ApiResponse<LoginResult>>
{
    public UserLoginDto UserLoginDto { get; } = userLoginDto;
}

public class LoginQueryHandler(IUserRepository _userRepository, IPasswordHash hash, IJwtTokenService jwtTokenService) : IQueryHandler<LoginQuery, ApiResponse<LoginResult>>
{
    public async Task<ApiResponse<LoginResult>> Handle(LoginQuery query, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(query.UserLoginDto.Email, cancellationToken);

        if (user == null || !hash.VerifyPassword(user, query.UserLoginDto.Password))
            return ApiResponse<LoginResult>.BadRequest("Invalid email or password.");

        var token = jwtTokenService.CreateAccessToken(user);

        if (token == null)
            return ApiResponse<LoginResult>.Unauthorized("Failed to generate access token.");

        return ApiResponse<LoginResult>.Ok(token);
    }
}