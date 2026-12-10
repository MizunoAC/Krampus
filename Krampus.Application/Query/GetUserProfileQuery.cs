using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Repository;

namespace Krampus.Application.Query;

public class GetUserProfileQuery : IQuery<ApiResponse<UserProfileDto>>
{

}

public class GetUserProfileQueryHandler(IUserRepository _userRepository, ICurrentUser currentUser ) : IQueryHandler<GetUserProfileQuery, ApiResponse<UserProfileDto>>
{
    public async Task<ApiResponse<UserProfileDto>> Handle(GetUserProfileQuery query, CancellationToken cancellationToken)
    {
        var currentUserId = currentUser.UserId;

        var userProfile = await _userRepository.GetUserProfileByUserIdAsync(currentUserId, cancellationToken);

        if (userProfile == null)
            return ApiResponse<UserProfileDto>.NotFound("User profile not found.");

        return ApiResponse<UserProfileDto>.Ok(new UserProfileDto
        {
            FirstName = userProfile.FirstName,
            LastName = userProfile.LastName,
            PhoneNumber = userProfile.PhoneNumber,
            CountryCode = userProfile.CountryCode,
            BirthDate = userProfile.BirthDate,
            AvatarUrl = userProfile.AvatarUrl,
            Bio = userProfile.Bio
        });
    }
}