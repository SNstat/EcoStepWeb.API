using EcoStepWeb.Business.Dtos;
using EcoStepWeb.Business.Mappers;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IActivityService
{
    Task<List<ActivityDto>> GetAllAsync(string userName, int page);
    Task<List<ActivityDto>> GetOrganizedAsync(string userName, int pageNumber);
    Task<List<ActivityDto>> GetJoinedAsync(string userName, int pageNumber);
    Task<ActivityDto?> GetByIdAsync(int id, string userName);
    Task<ActivityDto> CreateAsync(ActivityDto dto);
    Task<ActivityDto?> UpdateAsync(int id, ActivityDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> JoinAsync(int activityId, int userId);
    Task<bool> LeaveAsync(int activityId, int userId);
    Task<bool> ActivateCodeAsync(int activityId, int userId);
}

public class ActivityService(AppDbContext context, ActivityMapper activityMapper) : IActivityService
{
    public async Task<List<ActivityDto>> GetAllAsync(string userName, int pageNumber)
    {
        var query = context.Activities
            .Where(a => a.EndingDateTime >= DateTime.Now
                || a.Organizer.UserName == userName
                || context.ActivityRegistrations
                    .Any(r => r.ActivityId == a.Id && r.User.UserName == userName))
            .OrderBy(a => a.StartingDateTime);

        return await GetPageAsync(query, userName, pageNumber);
    }

    public async Task<List<ActivityDto>> GetOrganizedAsync(string userName, int pageNumber)
    {
        var query = context.Activities
            .Where(a => a.Organizer.UserName == userName)
            .OrderByDescending(a => a.StartingDateTime);

        return await GetPageAsync(query, userName, pageNumber);
    }

    public async Task<List<ActivityDto>> GetJoinedAsync(string userName, int pageNumber)
    {
        var query = context.Activities
            .Where(a => context.ActivityRegistrations
                .Any(r => r.ActivityId == a.Id && r.User.UserName == userName))
            .OrderByDescending(a => a.StartingDateTime);

        return await GetPageAsync(query, userName, pageNumber);
    }

    private async Task<List<ActivityDto>> GetPageAsync(IQueryable<Activity> query, string userName, int pageNumber)
    {
        var skipActivities = pageNumber - 1;

        var activities = await activityMapper.MapActivitiesToDtos(query
            .Skip(skipActivities * Constants.ACTIVITYPAGESIZE)
            .Take(Constants.ACTIVITYPAGESIZE))
            .ToListAsync();

        return await AppendAdditionalDtoInfoAsync(activities, userName);
    }

    public async Task<ActivityDto?> GetByIdAsync(int id, string userName)
    {
        var activity = await activityMapper.MapActivitiesToDtos(context.Activities
            .Where(a => a.Id == id))
            .FirstOrDefaultAsync();

        if (activity == null)
            return null;

        var result = await AppendAdditionalDtoInfoAsync([activity], userName);

        return result[0];
    }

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

        if (targetActivity == null)
            return null;

        activityMapper.MapUpdateActivityWithDto(dto, targetActivity);

        await context.SaveChangesAsync();

        var responseDto = activityMapper.MapActivityToDto(targetActivity);

        return responseDto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var targetActivity = await context.Activities
            .FirstOrDefaultAsync(a => a.Id == id);

        if (targetActivity == null)
            return false;

        var attendedUserIds = await context.ActivityRegistrations
            .Where(r => r.ActivityId == id && r.RegistrationStatus == RegistrationStatus.Attended)
            .Select(r => r.UserId)
            .ToListAsync();

        context.Activities.Remove(targetActivity);

        await context.SaveChangesAsync();

        foreach (var userId in attendedUserIds)
        {
            await RecalculateTotalPointsAsync(userId);
        }

        return true;
    }

    public async Task<bool> JoinAsync(int activityId, int userId)
    {
        if (!await context.Activities.AnyAsync(a => a.Id == activityId))
            return false;

        var targetRegistration = await context.ActivityRegistrations
            .FirstOrDefaultAsync(r => r.ActivityId == activityId && r.UserId == userId);

        if (targetRegistration == null)
        {
            var newRegistration = new ActivityRegistration
            {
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

        if (targetRegistration == null || targetRegistration.RegistrationStatus == RegistrationStatus.Cancelled)
        {
            return false;
        }

        targetRegistration.RegistrationStatus = RegistrationStatus.Cancelled;

        await context.SaveChangesAsync();

        await RecalculateTotalPointsAsync(userId);

        return true;
    }

    public async Task<bool> ActivateCodeAsync(int activityId, int userId)
    {
        var targetRegistration = await context.ActivityRegistrations
            .FirstOrDefaultAsync(r => r.ActivityId == activityId && r.UserId == userId);

        if (targetRegistration == null || targetRegistration.RegistrationStatus != RegistrationStatus.Registered)
            return false;

        targetRegistration.RegistrationStatus = RegistrationStatus.Attended;

        await context.SaveChangesAsync();

        await RecalculateTotalPointsAsync(userId);

        return true;
    }

    private async Task RecalculateTotalPointsAsync(int userId)
    {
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
    }

    private async Task<List<ActivityDto>> AppendAdditionalDtoInfoAsync(List<ActivityDto> activities, string userName)
    {
        var activityIds = activities.Select(a => a.Id)
            .ToList();

        var registrations = await context.ActivityRegistrations
            .Include(r => r.User)
            .Where(r => activityIds.Contains(r.ActivityId) && r.RegistrationStatus != RegistrationStatus.Cancelled)
            .ToListAsync();

        foreach (var activity in activities)
        {
            var activityRegistrations = registrations
                .Where(r => r.ActivityId == activity.Id)
                .ToList();

            var userRegistration = activityRegistrations
                .FirstOrDefault(r => r.User.UserName == userName);

            activity.RegistrationCount = activityRegistrations.Count;
            activity.HasJoined = userRegistration != null;
            activity.HasAttended = userRegistration?.RegistrationStatus == RegistrationStatus.Attended;
        }

        return activities;
    }
}
