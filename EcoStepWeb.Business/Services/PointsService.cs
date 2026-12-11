using EcoStepWeb.Business.DTOs;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IPointsService
{
    Task<PointsTotalDto> GetTotalAsync(int userId);
    Task<PointsTotalDto> SaveAsync(int userId, List<PointsEntryDto> dtos);
}

public class PointsService(AppDbContext context) : IPointsService
{
    public async Task<PointsTotalDto> GetTotalAsync(int userId)
    {
        var targetUser = await context.Users
            .FirstAsync(u => u.Id == userId);

        return new PointsTotalDto { Total = targetUser.TotalEcoPoints };
    }

    public async Task<PointsTotalDto> SaveAsync(int userId, List<PointsEntryDto> dtos)
    {
        foreach (var dto in dtos)
        {
            if (dto.Source == "Steps")
            {
                await SaveStepPointsAsync(userId, dto);
            }
            else if (dto.Source == "Activity")
            {
                await SaveActivityPointsAsync(userId, dto);
            }       
        }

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

        var totalPoints = new PointsTotalDto {
            Total = targetUser.TotalEcoPoints
        };

        return totalPoints;
    }

    private async Task SaveStepPointsAsync(int userId, PointsEntryDto dto)
    {
        var date = DateTime.Parse(dto.UniqueKey);

        var targetLog = await context.DailyStepLogs
            .FirstOrDefaultAsync(d => d.UserId == userId && d.Date == date);

        if (targetLog is null)
        {
            targetLog = new DailyStepLog {
                UserId = userId,
                Date = date
            };

            context.DailyStepLogs.Add(targetLog);
        }

        targetLog.AwardedPoints = dto.Points;

        await context.SaveChangesAsync();
    }

    private async Task SaveActivityPointsAsync(int userId, PointsEntryDto dto)
    {
        var activityId = int.Parse(dto.UniqueKey);

        var targetRegistration = await context.ActivityRegistrations
            .Include(r => r.Activity)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ActivityId == activityId);

        if (targetRegistration is null ||
            targetRegistration.RegistrationStatus != RegistrationStatus.Registered)
        {
            return;
        }

        if (targetRegistration.Activity.EndingDateTime > DateTime.Now)
        {
            return;
        }

        targetRegistration.RegistrationStatus = RegistrationStatus.Attended;

        await context.SaveChangesAsync();
    }
}