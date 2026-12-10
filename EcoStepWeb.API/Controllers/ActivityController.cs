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
public class ActivityController(IActivityService activityService, IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ActivityDto>>> GetAll()
    {
        var activities = await activityService.GetAllAsync();
        return Ok(activities);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityDto>> GetById(int id)
    {
        var activity = await activityService.GetByIdAsync(id);

        if (activity == null)
            return NotFound();

        return Ok(activity);
    }

    [HttpPost]
    public async Task<ActionResult<ActivityDto>> Create(ActivityDto request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var organizer = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (organizer is null)
            return NotFound();

        request.OrganizerId = organizer.Id;

        var createdActivity = await activityService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = createdActivity.Id }, createdActivity);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ActivityDto>> Update(int id, ActivityDto request)
    {
        var errorMessage = RequestValidator.Validate(request);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var updatedActivity = await activityService.UpdateAsync(id, request);

        if (updatedActivity is null)
            return NotFound();

        return Ok(updatedActivity);
    }
}
