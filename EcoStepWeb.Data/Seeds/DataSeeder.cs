using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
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
            FirstName = "Šimun",
            LastName = "Ćosić",
            UserName = "SNstat",
            RegistrationDate = DateTime.UtcNow,
            UserRole = UserRole.Admin
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "tuljan");

        var user1 = new User
        {
            FirstName = "Borna",
            LastName = "Bolfek",
            UserName = "Heat",
            RegistrationDate = DateTime.UtcNow,
            UserRole = UserRole.User
        };
        user1.PasswordHash = passwordHasher.HashPassword(user1, "pass");

        var user2 = new User
        {
            FirstName = "User",
            LastName = "User",
            UserName = "User",
            RegistrationDate = DateTime.UtcNow,
            UserRole = UserRole.User
        };
        user2.PasswordHash = passwordHasher.HashPassword(user2, ".");

        var user3 = new User
        {
            FirstName = "Pero",
            LastName = "Perić",
            UserName = "pp",
            RegistrationDate = DateTime.UtcNow,
            UserRole = UserRole.User
        };
        user3.PasswordHash = passwordHasher.HashPassword(user3, "pp12345");

        context.Users.AddRange(admin, user1, user2, user3);

        await context.SaveChangesAsync();

        var activity1 = new Activity
        {
            Title = "Čišćenje šume",
            Description = "Organizirano čišćenje šumskog područja.",
            Location = "Varaždin",
            StartingDateTime = new DateTime(2026, 12, 9, 9, 0, 0),
            EndingDateTime = new DateTime(2026, 12, 10, 13, 0, 0),
            PointsForParticipation = 10,
            MaxParticipants = 50,
            OrganizerId = admin.Id
        };

        var activity2 = new Activity
        {
            Title = "Sadnja drveća",
            Description = "Sadnja novih stabala u gradskom parku.",
            Location = "Zagreb",
            StartingDateTime = new DateTime(2026, 12, 16, 10, 0, 0),
            EndingDateTime = new DateTime(2026, 12, 16, 13, 0, 0),
            PointsForParticipation = 20,
            MaxParticipants = 45,
            OrganizerId = user1.Id
        };

        var activity3 = new Activity
        {
            Title = "Uređenje parka",
            Description = "Uređenje zelenih površina i sadnja cvijeća.",
            Location = "Čakovec",
            StartingDateTime = new DateTime(2026, 12, 21, 8, 30, 0),
            EndingDateTime = new DateTime(2026, 12, 21, 11, 30, 0),
            PointsForParticipation = 15,
            MaxParticipants = 30,
            OrganizerId = user3.Id
        };

        context.Activities.AddRange(activity1, activity2, activity3);

        await context.SaveChangesAsync();
    }
}