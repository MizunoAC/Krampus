using Krampus.Application.Command;
using Krampus.Application.Query;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Krampus.API.Controllers;


[ApiController]
[Route("api/v1/Krampus/[controller]")]
public class UsersController(IDispatcher dispatcher) : ControllerBase
{
    /// <summary>
    /// Gets the profile of the authenticated user.
    /// </summary>
    /// <remarks>
    /// The user is identified from the access token. Returns 404 if the profile has not been completed yet.
    /// </remarks>
    /// <response code="200">Profile data of the current user.</response>
    /// <response code="401">Missing or invalid access token.</response>
    /// <response code="404">The user has not completed their profile yet.</response>
    [Authorize]
    [HttpGet("profile")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var result = await dispatcher.Query(new GetUserProfileQuery(), ct);
        return Ok(result);
    }

    /// <summary>
    /// Creates the profile of the authenticated user.
    /// </summary>
    /// <remarks>
    /// Completes the initial profile after registration.
    /// The user must be at least 18 years old.
    /// </remarks>
    /// <param name="userProfile">Personal data of the user.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Profile saved successfully.</response>
    /// <response code="400">Invalid data (for example, the user is under 18).</response>
    /// <response code="401">Missing or invalid access token.</response>
    [Authorize]
    [HttpPost("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateProfile(UserProfileDto userProfile, CancellationToken ct)
    {
        var result = await dispatcher.Send(new UserProfileCommand(userProfile), ct);
        return Ok(result);
    }


    /// <summary>
    /// Updates the profile of the authenticated user.
    /// </summary>
    /// <remarks>
    /// Updates the user's profile information.
    /// </remarks>
    /// <param name="userProfile">Personal data of the user.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Profile updated successfully.</response>
    /// <response code="400">Invalid data.</response>
    /// <response code="401">Missing or invalid access token.</response>
    [Authorize]
    [HttpPatch("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile(UserProfileDto userProfile, CancellationToken ct)
    {
        var result = await dispatcher.Send(new UpdateUserProfile(userProfile), ct);
        return Ok(result);
    }
}
