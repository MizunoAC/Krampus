using Krampus.Application.Contracts;
using Krampus.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Krampus.Infrastructure.Cryptography;

public class PasswordHash(IConfiguration configuration) : IPasswordHash 
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 600_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;
    private readonly byte[] _pepper = Encoding.UTF8.GetBytes(
         configuration["Security:Pepper"]
         ?? throw new InvalidOperationException("Missing 'Security:Pepper' secret."));

    public void SetPassword(User user, string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        user.Salt = RandomNumberGenerator.GetBytes(SaltSize);
        user.PasswordHash = EncriptPassword(password, user.Salt);
    }

    public byte[] EncriptPassword(string password, byte[] salt)
    {
        var encriptedPassword = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            Algorithm,
            KeySize);
        return HMACSHA256.HashData(_pepper, encriptedPassword);
    }

    public bool VerifyPassword(User user, string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        var encriptedPassword = EncriptPassword(password, user.Salt);
        return CryptographicOperations.FixedTimeEquals(encriptedPassword, user.PasswordHash);
    }

}
