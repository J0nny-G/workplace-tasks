using Microsoft.AspNetCore.Identity;
using WorkplaceTasks.Api.Models;

namespace WorkplaceTasks.Api.Data;

public static class SeedData
{
    public static async Task InitAsync(IServiceProvider services)
    {
        var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = ["admin", "manager", "member"];
        foreach (var r in roles)
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole(r));

        await Create(userMgr, "admin@example.com", "Password123!", "admin");
        await Create(userMgr, "manager@example.com", "Password123!", "manager");
        await Create(userMgr, "member@example.com", "Password123!", "member");
    }

    private static async Task Create(UserManager<ApplicationUser> mgr, string email, string pwd, string role)
    {
        if (await mgr.FindByEmailAsync(email) != null) return;

        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        await mgr.CreateAsync(user, pwd);
        await mgr.AddToRoleAsync(user, role);
    }
}
