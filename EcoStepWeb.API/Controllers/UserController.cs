using EcoStepWeb.API.Services;
using EcoStepWeb.Business.Dtos;
using EcoStepWeb.Business.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EcoStepWeb.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> Register(RegisterRequestDto request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var createdUser = await userService.RegisterAsync(request);

        if (createdUser == null)
            return Conflict();

        return Ok(createdUser);
    }

    [HttpGet("current")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("current")]
    public async Task<ActionResult<UserDto>> UpdateCurrentUser(UpdateUserRequestDto request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var updatedUser = await userService.ChangeNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!, request);

        if (updatedUser == null)
            return NotFound();

        return Ok(updatedUser);
    }

    [HttpPut("current/password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var changed = await userService.ChangePasswordAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!, request);

        if (!changed)
            return BadRequest("Old password is not correct.");

        return NoContent();
    }
}
