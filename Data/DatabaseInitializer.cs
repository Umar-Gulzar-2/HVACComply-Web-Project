using HvacComply.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HvacComply.Web.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
        using (var connection = factory.CreateConnection())
        {
            await connection.OpenAsync();
            var schemaPath = Path.Combine(environment.ContentRootPath, "Database", "Schema.sql");
            await Dapper.SqlMapper.ExecuteAsync(connection, await File.ReadAllTextAsync(schemaPath));
        }

        await SeedIdentityAsync(scope.ServiceProvider, configuration);

        if (configuration.GetValue<bool>("DemoSeed:Enabled"))
        {
            using var connection = factory.CreateConnection();
            await connection.OpenAsync();
            var seedPath = Path.Combine(environment.ContentRootPath, "Database", "Seed.sql");
            await Dapper.SqlMapper.ExecuteAsync(connection, await File.ReadAllTextAsync(seedPath));
        }
    }

    private static async Task SeedIdentityAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { AppRoles.Admin, AppRoles.Technician })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (!configuration.GetValue<bool>("DemoSeed:Enabled")) return;
        var password = configuration["DemoSeed:Password"] ?? "Demo@12345";

        const string companyId = "company_demo_001";
        var demos = new[]
        {
            new DemoAccount("marcus@summitcommercial.example", "Marcus Thompson", AppRoles.Admin, "", "", ""),
            new DemoAccount("james.rivera@summitcommercial.example", "James Rivera", AppRoles.Technician, "Universal", "4471902", "ESCO Institute"),
            new DemoAccount("priya.nair@summitcommercial.example", "Priya Nair", AppRoles.Technician, "Type II", "3318775", "Mainstream Engineering"),
            new DemoAccount("tom.becker@summitcommercial.example", "Tom Becker", AppRoles.Technician, "", "", ""),
            new DemoAccount("angela.brooks@summitcommercial.example", "Angela Brooks", AppRoles.Technician, "", "", "")
        };

        foreach (var demo in demos)
        {
            var user = await userManager.FindByEmailAsync(demo.Email);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = demo.Email,
                    Email = demo.Email,
                    EmailConfirmed = true,
                    FullName = demo.Name,
                    CompanyId = companyId,
                    IsActive = demo.Email != "angela.brooks@summitcommercial.example",
                    EpaCertType = NullIfEmpty(demo.CertType),
                    EpaCertNumber = NullIfEmpty(demo.CertNumber),
                    EpaCertOrg = NullIfEmpty(demo.CertOrg)
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException("Could not create demo user: " + string.Join("; ", result.Errors.Select(x => x.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, demo.Role))
                await userManager.AddToRoleAsync(user, demo.Role);
        }
    }

    private static string? NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;
    private sealed record DemoAccount(string Email, string Name, string Role, string CertType, string CertNumber, string CertOrg);
}
