using API.W.Movies.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.DAL
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, IConfiguration config)
        {
            await context.Database.MigrateAsync();

            var adminUsername = config["Admin:Username"] ?? "admin";
            var adminEmail = config["Admin:Email"] ?? "admin@apimovies.local";
            var adminPassword = config["Admin:Password"] ?? "Admin123!";

            var adminExists = await context.Users.AnyAsync(u => u.Role == "Admin");
            if (adminExists) return;

            context.Users.Add(new User
            {
                Username = adminUsername,
                Email = adminEmail,
                FullName = "Administrador",
                Role = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                CreatedDate = DateTime.UtcNow,
            });

            await context.SaveChangesAsync();
        }
    }
}
