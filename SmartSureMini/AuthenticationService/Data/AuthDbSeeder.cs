using AuthenticationService.Helpers;
using AuthenticationService.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Data;

public static class AuthDbSeeder
{
    public static async Task SeedAdminUserAsync(AuthDbContext dbContext, IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var enabled = configuration.GetValue<bool?>("SeedAdmin:Enabled") ?? true;
        if (!enabled)
        {
            return;
        }

        var email = (configuration["SeedAdmin:Email"] ?? "admin@smartsure.local").Trim().ToLowerInvariant();
        var password = configuration["SeedAdmin:Password"] ?? "Admin@123";
        var firstName = (configuration["SeedAdmin:FirstName"] ?? "System").Trim();
        var lastName = (configuration["SeedAdmin:LastName"] ?? "Admin").Trim();

        var exists = await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken);
        if (exists)
        {
            return;
        }

        PasswordHasher.HashPassword(password, out var passwordHash, out var passwordSalt);

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
