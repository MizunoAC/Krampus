using Krampus.Application.Command;
using Krampus.Application.Query;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Krampus.API.Controllers
{
    [ApiController]
    [Route("api/v1/Krampus/[controller]")]

    public class AuthController(IDispatcher dispatcher) : ControllerBase
    {
        /// <summary>
        /// Registers a new user account.
        /// </summary>
        /// <remarks>
        /// Only the email, password and display name are required. The account is created with the
        /// <c>Buyer</c> role. The rest of the personal data is completed later through the profile endpoint.
        /// </remarks>
        /// <param name="userDto">Email, password and display name of the new user.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <response code="200">User registered. The body contains the new user id.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="409">The email is already registered.</response>
        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] UserDto userDto, CancellationToken ct)
        {
            var result = await dispatcher.Send(new RegisterNewUserCommand(userDto), ct);
            return Ok(result);
        }

        /// <summary>
        /// Authenticates a user and issues an access token.
        /// </summary>
        /// <remarks>
        /// Returns a signed JWT (RS256). Send it in the <c>Authorization: Bearer {token}</c> header
        /// to access protected endpoints. The same error is returned for an unknown email and a wrong
        /// password, so the response does not reveal which emails exist.
        /// </remarks>
        /// <param name="loginDto">Email and password.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <response code="200">Login successful. The body contains the access token.</response>
        /// <response code="401">Invalid email or password.</response>
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType<LoginResult>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto, CancellationToken ct)
        {
            var result = await dispatcher.Query(new LoginQuery(loginDto), ct);
            return Ok(result);
        }
    }
}