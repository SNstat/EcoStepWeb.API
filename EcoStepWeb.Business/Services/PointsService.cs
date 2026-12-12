using EcoStepWeb.Business.Dtos;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IPointsService
{
    Task<PointsTotalDto> GetTotalAsync(int userId);
    Task<bool> SaveAsync(int userId, PointsEntryDto dto);
}

public class PointsService(AppDbContext context) : IPointsService
{
    public async Task<PointsTotalDto> GetTotalAsync(int userId)
    {
        var userTotal = await context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.TotalEcoPoints)
            .FirstAsync();

        var higherPlacedPlayersCount = await context.Users
            .CountAsync(u => !u.IsAdmin && u.TotalEcoPoints > userTotal);

        return new PointsTotalDto
        {
            Total = userTotal,
            Rank = higherPlacedPlayersCount + 1
        };
    }

    public async Task<bool> SaveAsync(int userId, PointsEntryDto dto)
    {
        var saved = false;

        if (dto.Source == "Steps")
        {
            saved = await SaveStepPointsAsync(userId, dto);
        }
        else if (dto.Source == "Activity")
        {
            saved = await SaveActivityPointsAsync(userId, dto);
        }

        if (!saved)
            return false;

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

    private async Task<bool> SaveStepPointsAsync(int userId, PointsEntryDto dto)
    {
        if (!DateTime.TryParse(dto.UniqueKey, out var date))
            return false;

        var targetLog = await context.DailyStepLogs
            .FirstOrDefaultAsync(d => d.UserId == userId && d.Date == date);

        if (targetLog == null)
        {
            targetLog = new DailyStepLog
            {
                UserId = userId,
                Date = date
            };

            context.DailyStepLogs.Add(targetLog);
        }

        targetLog.AwardedPoints = dto.Points;

        return true;
    }

    private async Task<bool> SaveActivityPointsAsync(int userId, PointsEntryDto dto)
    {
        if (!int.TryParse(dto.UniqueKey, out var activityId))
            return false;

        var targetRegistration = await context.ActivityRegistrations
            .Include(r => r.Activity)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ActivityId == activityId);

        if (targetRegistration == null ||
            targetRegistration.RegistrationStatus != RegistrationStatus.Registered)
        {
            return false;
        }

        if (targetRegistration.Activity.StartingDateTime > DateTime.Now)
        {
            return false;
        }

        targetRegistration.RegistrationStatus = RegistrationStatus.Attended;

        return true;
    }
}