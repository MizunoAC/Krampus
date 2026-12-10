using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class UserProfileCommand(UserProfileDto userProfile) : ICommand<ApiResponse>
{
    public UserProfileDto UserProfile { get; } = userProfile;
}

public class UserProfileCommandHandler(IUserRepository _userRepository, ICurrentUser currentUser, IUnitOfWork uow) : ICommandHandler<UserProfileCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UserProfileCommand command, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId;

        if (command.UserProfile.BirthDate > DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18))
            return ApiResponse.BadRequest("You must be at least 18 years old.");

        var userProfile = new UserProfile
        {
            UserId = user,
            FirstName = command.UserProfile.FirstName,
            LastName = command.UserProfile.LastName,
            PhoneNumber = command.UserProfile.PhoneNumber,
            CountryCode = command.UserProfile.CountryCode,
            BirthDate = command.UserProfile.BirthDate,
            AvatarUrl = command.UserProfile.AvatarUrl,
            Bio = command.UserProfile.Bio
        };

        _userRepository.AddUserProfileAsync(userProfile, cancellationToken);

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse.Ok("Profile saved.");
    }
}