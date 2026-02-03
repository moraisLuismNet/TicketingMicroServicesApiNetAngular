using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UsersMicroService.Domain.Entities;
using UsersMicroService.Domain.Enums;

namespace UsersMicroService.Infrastructure.Persistence.Common;

public static class DbSeeder
{
    public static async Task SeedAsync(UsersMicroService.Infrastructure.Persistence.UsersDbContext context)
    {
        var seedUsers = new List<User>
        {
            new User
            {
                Username = "luism.desarrollo",
                Email = "luism.desarrollo@gmail.com",
                FullName = "luism.desarrollo",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = UserRole.Admin,
                IsActive = true
            },
            new User
            {
                Username = "LuismDev",
                Email = "morais.luism.dev@gmail.com",
                FullName = "LuismDev",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = UserRole.Agent,
                IsActive = true
            },
            new User
            {
                Username = "LuisM",
                Email = "morais.luism.net@gmail.com",
                FullName = "LuisM",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("12345678"),
                Role = UserRole.Customer,
                IsActive = true
            }
        };

        foreach (var seedUser in seedUsers)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == seedUser.Username);
            if (existingUser != null)
            {
                existingUser.Email = seedUser.Email;
                existingUser.FullName = seedUser.FullName;
                existingUser.Role = seedUser.Role;
                existingUser.IsActive = seedUser.IsActive;
                
                context.Users.Update(existingUser);
            }
            else
            {
                await context.Users.AddAsync(seedUser);
            }
        }

        await context.SaveChangesAsync();
    }
}
