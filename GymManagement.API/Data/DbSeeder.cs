using GymManagement.API.Models;
using Microsoft.AspNetCore.Identity;

namespace GymManagement.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        string[] roles = { "Admin", "Trainer", "Member" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@gym.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!context.MembershipPlans.Any())
        {
            context.MembershipPlans.AddRange(
                new MembershipPlan { Name = "Monthly Plan", Description = "Full gym access for 30 days", Price = 35m, DurationInDays = 30 },
                new MembershipPlan { Name = "Quarterly Plan", Description = "Full gym access for 90 days + 2 PT sessions", Price = 90m, DurationInDays = 90 },
                new MembershipPlan { Name = "Annual Plan", Description = "All-inclusive access for 365 days", Price = 300m, DurationInDays = 365 }
            );
            await context.SaveChangesAsync();
        }
    }
}