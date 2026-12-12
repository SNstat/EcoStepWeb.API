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

        var activities = new List<Activity>
        {
            CreateMockActivity("Čišćenje šume", "Organizirano čišćenje šumskog područja.", "Varaždin", new DateTime(2026, 11, 8, 9, 0, 0), 4, user1),
            CreateMockActivity("Sadnja drveća", "Sadnja novih stabala u gradskom parku.", "Zagreb", new DateTime(2026, 11, 15, 10, 0, 0), 3, user2),
            CreateMockActivity("Uređenje parka", "Uređenje zelenih površina i sadnja cvijeća.", "Čakovec", new DateTime(2026, 11, 22, 8, 30, 0), 3, user3),
            CreateMockActivity("Čišćenje obale Drave", "Skupljanje otpada uz obalu rijeke.", "Osijek", new DateTime(2026, 11, 29, 9, 0, 0), 4, user1),
            CreateMockActivity("Radionica kompostiranja", "Kako napraviti kompost od kućnog otpada.", "Varaždin", new DateTime(2026, 12, 5, 17, 0, 0), 2, user2),
            CreateMockActivity("Sakupljanje elektroničkog otpada", "Prikupljanje starih uređaja i baterija za recikliranje.", "Zagreb", new DateTime(2026, 12, 14, 10, 0, 0), 5, user3),
            CreateMockActivity("Uklanjanje divljeg odlagališta", "Čišćenje nelegalno odloženog otpada uz cestu.", "Čakovec", new DateTime(2026, 12, 16, 8, 0, 0), 3, user1),
            CreateMockActivity("Čišćenje plaže", "Skupljanje plastike i otpada s plaže.", "Split", new DateTime(2026, 12, 18, 9, 0, 0), 3, user2),
            CreateMockActivity("Sadnja živice", "Sadnja autohtonih grmova uz školsko igralište.", "Koprivnica", new DateTime(2026, 12, 19, 10, 0, 0), 3, user3),
            CreateMockActivity("Čišćenje podmorja", "Ronioci i volonteri vade otpad iz mora.", "Rijeka", new DateTime(2026, 12, 20, 11, 0, 0), 4, user1),
            CreateMockActivity("Uklanjanje invazivnih biljaka", "Uklanjanje ambrozije i drugih invazivnih vrsta.", "Varaždin", new DateTime(2026, 12, 22, 9, 0, 0), 3, user2),
            CreateMockActivity("Čišćenje jezera", "Skupljanje otpada oko jezera.", "Zagreb", new DateTime(2026, 12, 27, 9, 0, 0), 4, user3),
            CreateMockActivity("Predavanje o recikliranju", "Kako pravilno razvrstati otpad.", "Čakovec", new DateTime(2027, 1, 8, 18, 0, 0), 2, user1),
            CreateMockActivity("Sakupljanje plastičnih boca", "Prikupljanje ambalaže za recikliranje u kvartu.", "Osijek", new DateTime(2027, 1, 10, 10, 0, 0), 2, user2),
            CreateMockActivity("Sadnja gradskog vrta", "Uređenje zajedničkog ekološkog vrta.", "Rijeka", new DateTime(2027, 1, 16, 10, 0, 0), 3, user3),
            CreateMockActivity("Čišćenje potoka", "Uklanjanje otpada iz potoka i okolice.", "Koprivnica", new DateTime(2027, 1, 23, 9, 0, 0), 4, user1),
            CreateMockActivity("Pošumljavanje opožarenog područja", "Sadnja sadnica na području stradalom u požaru.", "Split", new DateTime(2027, 2, 6, 8, 0, 0), 6, user2),
            CreateMockActivity("Sadnja voćnjaka", "Sadnja voćaka u školskom dvorištu.", "Čakovec", new DateTime(2027, 2, 20, 10, 0, 0), 4, user3),
            CreateMockActivity("Čišćenje brda", "Skupljanje otpada uz planinarske staze.", "Zagreb", new DateTime(2027, 3, 6, 8, 0, 0), 5, user1),
            CreateMockActivity("Čišćenje obale Save", "Skupljanje plastike i otpada uz rijeku.", "Zagreb", new DateTime(2027, 3, 20, 9, 0, 0), 3, user2)
        };

        context.Activities.AddRange(activities);

        await context.SaveChangesAsync();
    }

    private static Activity CreateMockActivity(string title, string description, string location,
        DateTime startingDateTime, int durationHours, User organizer)
    {
        return new Activity
        {
            Title = title,
            Description = description,
            Location = location,
            StartingDateTime = startingDateTime,
            EndingDateTime = startingDateTime.AddHours(durationHours),
            PointsForParticipation = durationHours * 20,
            ActivationCode = "12345678",
            OrganizerId = organizer.Id
        };
    }
}