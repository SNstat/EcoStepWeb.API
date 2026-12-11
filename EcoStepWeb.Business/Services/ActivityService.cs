using EcoStepWeb.Business.DTOs;
using EcoStepWeb.Business.Mappers;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IActivityService
{
    Task<List<ActivityDto>> GetAllAsync();
    Task<ActivityDto?> GetByIdAsync(int id);
    Task<ActivityDto> CreateAsync(ActivityDto dto);
    Task<ActivityDto?> UpdateAsync(int id, ActivityDto dto);
    Task<bool> JoinAsync(int activityId, int userId);
    Task<bool> LeaveAsync(int activityId, int userId);
}

public class ActivityService(AppDbContext context, ActivityMapper activityMapper) : IActivityService
{
    public Task<List<ActivityDto>> GetAllAsync()
        => activityMapper.MapActivitiesToDtos(context.Activities).ToListAsync();

    public Task<ActivityDto?> GetByIdAsync(int id)
        => activityMapper.MapActivitiesToDtos(context.Activities.Where(a => a.Id == id)).FirstOrDefaultAsync();


    public async Task<ActivityDto> CreateAsync(ActivityDto dto)
    {
        var newActivity = activityMapper.MapDtoToActivity(dto);

        context.Activities.Add(newActivity);

        await context.SaveChangesAsync();

        var responseDto = await activityMapper.MapActivitiesToDtos(context.Activities
                               .Where(a => a.Id == newActivity.Id))
                               .FirstAsync();

        return responseDto;
    }

    public async Task<ActivityDto?> UpdateAsync(int id, ActivityDto dto)
    {
        var targetActivity = await context.Activities
            .Include(_ => _.Organizer)
            .FirstOrDefaultAsync(_ => _.Id == id);

        if (targetActivity is null)
            return null;

        activityMapper.MapUpdateActivityWithDto(dto, targetActivity);

        await context.SaveChangesAsync();

        var responseDto = activityMapper.MapActivityToDto(targetActivity);

        return responseDto;
    }

    public async Task<bool> JoinAsync(int activityId, int userId)
    {
        if (!await context.Activities.AnyAsync(a => a.Id == activityId))
            return false;

        var targetRegistration = await context.ActivityRegistrations
            .FirstOrDefaultAsync(r => r.ActivityId == activityId && r.UserId == userId);

        if (targetRegistration is null)
        {
            var newRegistration = new ActivityRegistration {
                ActivityId = activityId,
                UserId = userId
            };

            context.ActivityRegistrations.Add(newRegistration);
        }
        else if (targetRegistration.RegistrationStatus == RegistrationStatus.Cancelled)
        {
            targetRegistration.RegistrationStatus = RegistrationStatus.Registered;
        }

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> LeaveAsync(int activityId, int userId)
    {
        var targetRegistration = await context.ActivityRegistrations
            .FirstOrDefaultAsync(r => r.ActivityId == activityId && r.UserId == userId);

        if (targetRegistration is null || targetRegistration.RegistrationStatus == RegistrationStatus.Cancelled)
        {
            return false;
        }

        targetRegistration.RegistrationStatus = RegistrationStatus.Cancelled;

        await context.SaveChangesAsync();

        var stepPoints = await context.DailyStepLogs
            .Where(d => d.UserId == userId)
            .SumAsync(d => d.AwardedPoints);

        var activityPoints = await context.ActivityRegistrations
            .Where(r => r.UserId == userId && r.RegistrationStatus == RegistrationStatus.Attended)
            .SumAsync(r => r.Activity.PointsForParticipation);

        var targetUser = await context.Users
            .FirstAsync(u => u.Id == userId);

        targetUser.TotalEcoPoints = stepPoints + activityPoints;

        await context.SaveChangesAsync();

        return true;
    }
}
