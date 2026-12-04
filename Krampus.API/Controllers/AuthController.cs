using Krampus.Application.Command;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Krampus.API.Controllers
{
    [ApiController]
    [Route("api/v1/Krampus/[controller]")]

    public class AuthController(IDispatcher dispatcher) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            var result =await dispatcher.Send(new RegisterNewUserCommand(userDto));
            return Ok();
        }
    }
}
