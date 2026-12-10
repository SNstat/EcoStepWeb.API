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
        {
            return null;
        }
            

        activityMapper.MapUpdateActivityWithDto(dto, targetActivity);

        await context.SaveChangesAsync();

        var responseDto = activityMapper.MapActivityToDto(targetActivity);

        return responseDto;
    }

    public async Task<bool> JoinAsync(int activityId, int userId)
    {
        if (!await context.Activities.AnyAsync(a => a.Id == activityId))
        {
            return false;
        }
            

        var registration = await context.ActivityRegistrations
            .FirstOrDefaultAsync(r => r.ActivityId == activityId && r.UserId == userId);

        if (registration is null)
        {
            context.ActivityRegistrations.Add(
                new ActivityRegistration
                {
                    ActivityId = activityId,
                    UserId = userId
                });
        }
        else
        {
            registration.RegistrationStatus = RegistrationStatus.Registered;
        }

        await context.SaveChangesAsync();

        return true;
    }
}
