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
public class ActivityController(IActivityService activityService, IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ActivityDto>>> GetAll([FromQuery] int page = 1)
    {
        var errorMessage = RequestValidator.ValidatePageNumber(page);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var userName = User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;

        var activities = await activityService.GetAllAsync(userName, page);

        foreach (var activity in activities)
        {
            if (activity.OrganizerUserName != userName)
                activity.ActivationCode = string.Empty;
        }

        return Ok(activities);
    }

    [HttpGet("organized")]
    public async Task<ActionResult<List<ActivityDto>>> GetOrganized([FromQuery] int page = 1)
    {
        var errorMessage = RequestValidator.ValidatePageNumber(page);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var userName = User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;

        var activities = await activityService.GetOrganizedAsync(userName, page);

        return Ok(activities);
    }

    [HttpGet("joined")]
    public async Task<ActionResult<List<ActivityDto>>> GetJoined([FromQuery] int page = 1)
    {
        var errorMessage = RequestValidator.ValidatePageNumber(page);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var userName = User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;

        var activities = await activityService.GetJoinedAsync(userName, page);

        foreach (var activity in activities)
        {
            if (activity.OrganizerUserName != userName)
                activity.ActivationCode = string.Empty;
        }

        return Ok(activities);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityDto>> GetById(int id)
    {
        var userName = User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;

        var activity = await activityService.GetByIdAsync(id, userName);

        if (activity == null)
            return NotFound();

        if (activity.OrganizerUserName != userName)
            activity.ActivationCode = string.Empty;

        return Ok(activity);
    }

    [HttpPost]
    public async Task<ActionResult<ActivityDto>> Create(ActivityDto request)
    {
        var errorMessage = RequestValidator.Validate(request) ?? RequestValidator.ValidateCode(request.ActivationCode);

        if (errorMessage != null)
            return BadRequest(errorMessage);

        var organizer = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (organizer == null)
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

        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        var targetActivity = await activityService.GetByIdAsync(id, user.UserName);

        if (targetActivity == null)
            return NotFound();

        if (targetActivity.OrganizerId != user.Id && !user.IsAdmin)
            return Forbid();

        var updatedActivity = await activityService.UpdateAsync(id, request);

        if (updatedActivity == null)
            return NotFound();

        return Ok(updatedActivity);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        var targetActivity = await activityService.GetByIdAsync(id, user.UserName);

        if (targetActivity == null)
            return NotFound();

        if (targetActivity.OrganizerId != user.Id && !user.IsAdmin)
            return Forbid();

        var deleted = await activityService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id:int}/join")]
    public async Task<IActionResult> Join(int id)
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        var joined = await activityService.JoinAsync(id, user.Id);

        if (!joined)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}/join")]
    public async Task<IActionResult> Leave(int id)
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        var left = await activityService.LeaveAsync(id, user.Id);

        if (!left)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> ActivateCode(int id, ActivationCodeRequestDto request)
    {
        var user = await userService.GetByUserNameAsync(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (user == null)
            return NotFound();

        var targetActivity = await activityService.GetByIdAsync(id, user.UserName);

        if (targetActivity == null)
            return NotFound();

        if (targetActivity.HasAttended)
            return Conflict("Activation code was aldready used.");

        if (targetActivity.ActivationCode != request.ActivationCode)
            return BadRequest("Activation code is not correct.");

        var activated = await activityService.ActivateCodeAsync(id, user.Id);

        if (!activated)
            return NotFound();

        return NoContent();
    }
}
