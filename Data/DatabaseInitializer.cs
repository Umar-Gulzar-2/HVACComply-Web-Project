using HvacComply.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HvacComply.Web.Data;

public static class DatabaseInitializer
{
    private const string InitialMigrationId = "20261206153043_InitialIdentitySchema";

    public static async Task InitializeAsync(IServiceProvider services, IWebHostEnvironment environment)
    {
        await using var scope = services.CreateAsyncScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitialization");

        try
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await BaselineLegacyIdentitySchemaAsync(db);
            logger.LogInformation("Applying EF Core migrations for the Identity schema.");
            await db.Database.MigrateAsync();

            var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
            using var connection = factory.CreateConnection();
            await connection.OpenAsync();
            var schemaPath = Path.Combine(environment.ContentRootPath, "Database", "Schema.sql");
            logger.LogInformation("Ensuring Dapper business tables exist using {SchemaPath}.", schemaPath);
            await Dapper.SqlMapper.ExecuteAsync(connection, await File.ReadAllTextAsync(schemaPath));

            await EnsureRolesAsync(scope.ServiceProvider);
            logger.LogInformation("Database initialization completed successfully.");
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, "Database initialization failed. No demo data was inserted.");
            throw;
        }
    }

    private static async Task BaselineLegacyIdentitySchemaAsync(ApplicationDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetUserClaims', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetRoleClaims', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetUserLogins', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NOT NULL
               AND OBJECT_ID(N'dbo.AspNetUserTokens', N'U') IS NOT NULL
               AND (OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
                    OR NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory))
            BEGIN
                IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.__EFMigrationsHistory
                    (
                        MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,
                        ProductVersion nvarchar(32) NOT NULL
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261206153043_InitialIdentitySchema')
                    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
                    VALUES (N'20261206153043_InitialIdentitySchema', N'10.0.15');
            END;
            """;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task EnsureRolesAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AppRoles.Admin, AppRoles.Technician })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Could not create Identity role '{role}': {string.Join("; ", result.Errors.Select(x => x.Description))}");
            }
        }
    }
}
