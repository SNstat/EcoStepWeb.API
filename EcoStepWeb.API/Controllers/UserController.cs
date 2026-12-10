using EcoStepWeb.API.Services;
using EcoStepWeb.Business.DTOs;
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

        if (createdUser is null)
            return Conflict();

        return Ok(createdUser);
    }

    [HttpGet("current")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user is null)
            return NotFound();

        return Ok(user);
    }
}