using EcoStepWeb.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.Data.Seeds;

internal static class DataSeeder
{
    public static async Task SeedMockDataAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();

        var admin = new User
        {
            FirstName = "Admin",
            LastName = "Adminović",
            UserName = "Admin",
            RegistrationDate = DateTime.UtcNow,
            IsAdmin = true
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "admin123");

        var user1 = new User
        {
            FirstName = "Borna",
            LastName = "Bolfek",
            UserName = "Heat",
            RegistrationDate = DateTime.UtcNow
        };
        user1.PasswordHash = passwordHasher.HashPassword(user1, "Heat123");

        var user2 = new User
        {
            FirstName = "Rafael",
            LastName = "Čiček",
            UserName = "Rafa",
            RegistrationDate = DateTime.UtcNow
        };
        user2.PasswordHash = passwordHasher.HashPassword(user2, "Rafa123");

        var user3 = new User
        {
            FirstName = "Pero",
            LastName = "Perić",
            UserName = "User",
            RegistrationDate = DateTime.UtcNow
        };
        user3.PasswordHash = passwordHasher.HashPassword(user3, "user123");

        context.Users.AddRange(admin, user1, user2, user3);

        await context.SaveChangesAsync();

        var activity1 = new Activity
        {
            Title = "Čišćenje šume",
            Description = "Organizirano čišćenje šumskog područja.",
            Location = "Varaždin",
            StartingDateTime = new DateTime(2026, 12, 20, 9, 0, 0),
            EndingDateTime = new DateTime(2026, 12, 21, 13, 0, 0),
            PointsForParticipation = 10,
            ActivationCode = "ActCode1",
            OrganizerId = user1.Id
        };

        var activity2 = new Activity
        {
            Title = "Sadnja drveća",
            Description = "Sadnja novih stabala u gradskom parku.",
            Location = "Zagreb",
            StartingDateTime = new DateTime(2026, 12, 21, 10, 0, 0),
            EndingDateTime = new DateTime(2026, 12, 22, 13, 0, 0),
            PointsForParticipation = 20,
            ActivationCode = "ActCode2",
            OrganizerId = user2.Id
        };

        var activity3 = new Activity
        {
            Title = "Uređenje parka",
            Description = "Uređenje zelenih površina i sadnja cvijeća.",
            Location = "Čakovec",
            StartingDateTime = new DateTime(2026, 12, 24, 8, 30, 0),
            EndingDateTime = new DateTime(2026, 12, 25, 11, 30, 0),
            PointsForParticipation = 15,
            ActivationCode = "ActCode3",
            OrganizerId = user3.Id
        };

        context.Activities.AddRange(activity1, activity2, activity3);

        await context.SaveChangesAsync();
    }
}
