using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AutomationPortalApi.Entities;

namespace AutomationPortalApi.Data;

public static class DbInitializer
{
    public static async Task MigrateAndSeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        await db.Database.MigrateAsync();

        var username = config["SeedAdmin:Username"];
        var password = config["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("SeedAdmin belum diatur di user-secrets, akun admin tidak dibuat.");
            return;
        }

        if (await db.Users.AnyAsync(u => u.Username == username))
        {
            return;
        }

        var admin = new User { Username = username, Role = Roles.Admin };
        admin.PasswordHash = hasher.HashPassword(admin, password);
        db.Users.Add(admin);
        await db.SaveChangesAsync();

        logger.LogInformation("Akun admin {Username} dibuat dari konfigurasi SeedAdmin.", username);
    }
}
