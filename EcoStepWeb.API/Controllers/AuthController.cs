using EcoStepWeb.API.Authentication;
using EcoStepWeb.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoStepWeb.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IConfiguration config, IJwtKeyService jwtKeyService, IUserService userService) : ControllerBase
{
    public record LoginRequest(string UserName, string Password);

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return BadRequest("Username is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Password is required.");

        if (!await userService.CheckPasswordAsync(request.UserName, request.Password))
            return Unauthorized();

        var tokenString = jwtKeyService.GetTokenString(request.UserName, request.Password);

        return Ok(new { Token = tokenString });
    }
}
