using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopAccPoly.Models;
using ShopAccPoly.Services;

namespace ShopAccPoly.Data;

public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";
    private const string FixedAdminEmail = "Admin123@gmail.com";
    private const string FixedAdminPassword = "Admin123@";
    private const string LegacyAdminEmail = "nquocduy454@gmail.com";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var credentialMigrationService = scope.ServiceProvider.GetRequiredService<GameAccountCredentialMigrationService>();

        await context.Database.MigrateAsync();
        await credentialMigrationService.ProtectLegacyCredentialsAsync();

        foreach (var roleName in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var admin = await userManager.FindByEmailAsync(FixedAdminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = FixedAdminEmail,
                Email = FixedAdminEmail,
                EmailConfirmed = true,
                FullName = "ShopAccPoly Admin"
            };

            EnsureIdentitySucceeded(await userManager.CreateAsync(admin, FixedAdminPassword), "tao tai khoan Admin co dinh");
            EnsureIdentitySucceeded(await userManager.AddToRoleAsync(admin, AdminRole), "gan quyen Admin cho tai khoan co dinh");
        }
        else
        {
            admin.UserName = FixedAdminEmail;
            admin.Email = FixedAdminEmail;
            admin.EmailConfirmed = true;
            admin.FullName ??= "ShopAccPoly Admin";

            EnsureIdentitySucceeded(await userManager.UpdateAsync(admin), "cap nhat tai khoan Admin co dinh");
            if (!await userManager.IsInRoleAsync(admin, AdminRole))
            {
                EnsureIdentitySucceeded(await userManager.AddToRoleAsync(admin, AdminRole), "gan quyen Admin cho tai khoan co dinh");
            }

            var resetToken = await userManager.GeneratePasswordResetTokenAsync(admin);
            EnsureIdentitySucceeded(
                await userManager.ResetPasswordAsync(admin, resetToken, FixedAdminPassword),
                "dat lai mat khau Admin co dinh");
        }

        var admins = await userManager.GetUsersInRoleAsync(AdminRole);
        foreach (var otherAdmin in admins.Where(user =>
                     !string.Equals(user.Id, admin.Id, StringComparison.Ordinal)))
        {
            EnsureIdentitySucceeded(
                await userManager.RemoveFromRoleAsync(otherAdmin, AdminRole),
                "go quyen Admin khoi tai khoan khac");
        }

        var legacyAdmin = await userManager.FindByEmailAsync(LegacyAdminEmail);
        if (legacyAdmin is not null &&
            !string.Equals(legacyAdmin.Id, admin.Id, StringComparison.Ordinal))
        {
            EnsureIdentitySucceeded(
                await userManager.DeleteAsync(legacyAdmin),
                "xoa tai khoan Admin cu");
        }

        if (!await context.GameCategories.AnyAsync())
        {
            context.GameCategories.AddRange(
                new GameCategory { Name = "Free Fire", Slug = "free-fire" },
                new GameCategory { Name = "Lien Quan", Slug = "lien-quan" },
                new GameCategory { Name = "Valorant", Slug = "valorant" },
                new GameCategory { Name = "CFM", Slug = "cfm" });

            await context.SaveChangesAsync();
        }
    }

    private static void EnsureIdentitySucceeded(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"Khong the {operation}: {errors}");
    }
}
