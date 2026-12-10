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
public class PointsController(IPointsService pointsService, IUserService userService) : ControllerBase
{
    [HttpGet("total")]
    public async Task<ActionResult<PointsTotalDto>> GetMine()
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user is null)
            return NotFound();

        var summary = await pointsService.GetTotalAsync(user.Id);

        return Ok(summary);
    }

    [HttpPost]
    public async Task<ActionResult<PointsTotalDto>> Save(List<PointsEntryDto> request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user is null)
            return NotFound();

        var summary = await pointsService.SaveAsync(user.Id, request);

        return Ok(summary);
    }
}