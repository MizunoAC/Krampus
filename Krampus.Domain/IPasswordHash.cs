using Krampus.Domain.Entities;

namespace Krampus.Domain
{
    public interface IPasswordHash
    {
        void SetPassword(User user, string password);   
        bool VerifyPassword(User user, string password);
    }
}
