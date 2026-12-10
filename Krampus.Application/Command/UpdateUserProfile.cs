using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class UpdateUserProfile(UserProfileDto userProfile): ICommand<ApiResponse>
{
    public UserProfileDto UserProfileDto { get; } = userProfile;
}

public class UpdateUserProfileCommandHandler(IUserRepository _userRepository, IUnitOfWork uow, ICurrentUser currentUser) : ICommandHandler<UpdateUserProfile, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateUserProfile command, CancellationToken cancellationToken)
    {
        var currentUserId = currentUser.UserId;
        var dto = command.UserProfileDto;

        var profile = await _userRepository.GetUserProfileByUserIdAsync(currentUserId, cancellationToken);
        
        if (profile == null)
            return ApiResponse.NotFound("User profile not found.");

        profile.FirstName = dto.FirstName.Trim();
        profile.LastName = dto.LastName.Trim();
        profile.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();
        profile.Bio = string.IsNullOrWhiteSpace(dto.Bio) ? null : dto.Bio.Trim();
        profile.UpdatedAt = DateTime.UtcNow;

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse.Ok("User profile updated successfully.");
    }
}
