using Krampus.Application.Contracts;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Krampus.Infrastructure.Security;

public class JwtTokenService(IConfiguration _config) : IJwtTokenService
{
    private readonly SigningCredentials _credentials = LoadCredentials();
    private readonly JwtSecurityTokenHandler _handler = new();


    public LoginResult CreateAccessToken(User user)
    {
        var now = DateTime.UtcNow;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(now).ToString(), ClaimValueTypes.Integer64),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("role", user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            _config["Jwt:Issuer"],
            _config["Jwt:Audience"],
            claims,
            expires: DateTime.Now.AddMinutes(20),
            signingCredentials: _credentials);

        return new LoginResult
        {
            Token = _handler.WriteToken(token)
        };
    }
    private static SigningCredentials LoadCredentials()
    {
        var keyPath = Environment.GetEnvironmentVariable("JWT_PRIVATE_KEY");
        var privateKey = File.ReadAllText(keyPath)
            ?? throw new InvalidOperationException("Missing 'JWT_PRIVATE_KEY' option.");

        var rsa = RSA.Create();
        rsa.ImportFromPem(File.ReadAllText(keyPath));

        return new SigningCredentials(new RsaSecurityKey(rsa), SecurityAlgorithms.RsaSha256);
    }
}