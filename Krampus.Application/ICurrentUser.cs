namespace Krampus.Application
{
    public interface ICurrentUser
    {
        Guid UserId { get; }
        string Email { get; }
        string Role { get; }
    }
}