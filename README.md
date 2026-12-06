# HVAC Comply — ASP.NET Core MVC

A web MVC conversion of the uploaded HVAC Comply Expo/React Native app. The web version keeps the original visual language (deep navy administrator workspace, teal technician workspace, slate background, rounded white cards, amber review states, and the supplied HVAC Comply mark) and turns the preview data into persisted SQL Server data.

## Stack

- .NET 10 / ASP.NET Core MVC and Razor views
- ASP.NET Core Identity with a custom `ApplicationUser` and `Admin` / `Technician` roles
- EF Core SQL Server provider for Identity's built-in user, role, cookie, and password store
- Dapper for application data repositories (companies, job sites, AC models, appliances, service records, attention cases)
- Repository interfaces + implementations and constructor dependency injection
- Fetch/AJAX for project and AC model creation/updates/deletion, technician creation/updates/deletion, status updates, case resolution, and dynamic project-to-unit selection
- SQL Server Express (`.\SQLEXPRESS`) with a configurable `HvacComplyDb` connection string
- IIS folder publish profile and `web.config`

.NET 10 is the Long Term Support (LTS) target for this project and is appropriate for the Visual Studio version used in this setup.

## Open and run in Visual Studio

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Visual Studio 2026 version 18.0 or later supports .NET 10, so your previously reported Visual Studio 18.10.3 is suitable.
2. Extract this ZIP to a normal folder, for example `C:\Projects\HvacComplyWeb`.
3. Open `HvacComply.Web.sln` in Visual Studio.
4. Let NuGet restore packages. The first run needs internet access to download Dapper and the Microsoft Identity/EF packages.
5. Make sure SQL Server Express is installed and that `.\SQLEXPRESS` is reachable. The connection string is configurable through `ConnectionStrings__DefaultConnection`.
6. Press F5 or Ctrl+F5. On first start the app applies EF Core migrations for Identity, creates the Dapper business tables from `Database/Schema.sql`, and creates the `Admin` and `Technician` roles. It does not insert demo data.
7. Browse to `https://localhost:7034` if the browser does not open automatically.

### First real Admin account

Use **Create your company account** on the login page. The registration flow creates the company and assigns the new account the `Admin` role. Use a unique email address and a strong password that meets the Identity policy. Do this only after the database initializer has completed successfully. Subsequent technicians should be created by an authenticated Admin from **Technicians → Add technician**.

### EF migration commands

From the project directory, the exact commands used for the current Identity migration are:

```powershell
dotnet ef migrations add InitialIdentitySchema --project .\HvacComply.Web.csproj --startup-project .\HvacComply.Web.csproj --output-dir Data\Migrations
dotnet ef database update --project .\HvacComply.Web.csproj --startup-project .\HvacComply.Web.csproj
```

The migration command requires `dotnet-ef` 10.0.15 and the project uses matching EF Core 10.0.15 packages. The migration contains only Identity schema. The startup initializer runs `MigrateAsync()` and then the idempotent Dapper `Database/Schema.sql` script.

### Verify all 13 tables in SSMS

Connect to `HvacComplyDb` on `.`\SQLEXPRESS in SSMS and run:

```sql
SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables AS t
JOIN sys.schemas AS s ON s.schema_id = t.schema_id
WHERE s.name = N'dbo'
  AND t.name IN (N'AspNetUsers', N'AspNetRoles', N'AspNetUserClaims', N'AspNetRoleClaims',
                 N'AspNetUserLogins', N'AspNetUserRoles', N'AspNetUserTokens',
                 N'Companies', N'Projects', N'AcModels', N'AcUnits', N'ServiceRecords', N'AttentionCases')
ORDER BY t.name;
```

The result should contain exactly 13 rows: seven `AspNet*` Identity tables and six Dapper business tables. Also verify applied migrations with `SELECT * FROM dbo.__EFMigrationsHistory;`.

### Build and publish

```powershell
dotnet restore .\HvacComply.Web.sln
dotnet build .\HvacComply.Web.csproj -c Release
dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish
```

`Database/Schema.sql` is copied into the published output under `Database\Schema.sql`.

## What is dynamic

- Login, logout, company registration, role-based authorization and password management use ASP.NET Core Identity.
- Admin and Technician accounts land on different dashboards and receive different navigation/actions.
- Admin pages: dashboard, service history/export, project/site catalog, AC model catalog, technician accounts, attention review queue, company settings, profile. Administrators can create, edit, deactivate/reactivate, and permanently delete projects, AC models, and technician accounts.
- Technician pages: dashboard, job-site/unit service visit flow, first-time installation, appliance detail/history, records, read-only attention queue, profile and EPA 608 profile fields.
- New installations automatically create the first `Installation` history record and receive an ID such as `HVAC-2026-0005`.
- Service records are append-only. A technician does not edit/delete previously logged compliance history. Replacement visits deactivate the old appliance and hand off to the new-unit installation form.
- Project and AC-model deactivation is soft, so historical appliance/service data stays readable. Permanent deletion is separate and explicit: deleting a project also removes its installed units, service records and attention cases; deleting an AC model also removes its installed units and their service records/attention cases. A confirmation prompt warns about this cascade. Do not use permanent delete for records that must be retained for compliance/audit purposes.
- Deleting a technician permanently deletes the Identity login, role membership and account credentials. Historical service records are retained with the technician display name; only the `TechnicianId` link is cleared. An administrator can edit the technician's name, email/sign-in username, phone and EPA credentials, and can deactivate/reactivate the account.

## Administrator CRUD controls

Only users in the `Admin` role can access these management actions. The controllers also scope every read/update/delete by the signed-in user's `CompanyId`.

| Record | Create | Read | Update | Delete | Other controls |
|---|---|---|---|---|---|
| Technician | Technicians → Add technician | Team roster | Edit name, email/login, phone, EPA fields | Permanently delete Identity account | Deactivate/reactivate; historical service entries remain |
| AC model | AC Models → Add an AC model | AC model register | Edit manufacturer, model, type, capacity | Permanently delete model and dependent unit/history/case rows | Deactivate/reactivate |
| Project / job site | Catalog → Add project | Job sites list | Edit name, address, contact | Permanently delete project and dependent unit/history/case rows | Deactivate/reactivate |

All destructive operations use POST plus antiforgery validation. The database cascade operations for projects and AC models run in a SQL transaction.

## Database notes

- Identity tables are created by `ApplicationDbContext` / EF Core.
- Business tables are created by `Database/Schema.sql` and queried with Dapper.
- `Database/Schema.sql` creates the six Dapper business tables idempotently and is included in published output. It is never used to delete or recreate existing tables.
- EF migrations create and evolve only the seven Identity tables. Existing users and business records are not deleted automatically.
- Do not delete or reset `HvacComplyDb` to troubleshoot initialization; inspect the logged database error instead.
- Business repositories are in `Repositories/`; interfaces are in `Repositories/Interfaces/`. `IDbConnectionFactory` is registered as a singleton. Repositories are registered as scoped services in `Program.cs`.

## AJAX and layout sections

AJAX is implemented with `fetch()` in `wwwroot/js/site.js` and in the service form's project-to-unit dropdown. State-changing requests send the ASP.NET Core antiforgery token. `_Layout.cshtml` exposes both `@RenderSection("Styles", required: false)` and `@RenderSection("Scripts", required: false)`. Shared visual styles are in `wwwroot/css/site.css`.

## Local IIS deployment on Windows

1. Install the .NET 10 **ASP.NET Core Hosting Bundle** on the IIS machine. This installs the ASP.NET Core Module used by IIS.
2. Enable IIS in Windows Features. For a local test, enable **Internet Information Services**, **Web Management Tools**, and **World Wide Web Services → Application Development Features**. The Hosting Bundle provides the ASP.NET Core module.
3. In Visual Studio, right-click `HvacComply.Web` → **Publish** → choose the `IISFolder` profile, or run:

   ```powershell
   dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish
   ```

4. Create a folder such as `C:\inetpub\wwwroot\HvacComply` and copy the publish output into it.
5. For IIS, use SQL Server Express/SQL Server rather than LocalDB. Set the connection string in `appsettings.Production.json` or the IIS environment variable `ConnectionStrings__DefaultConnection`. On first startup, EF migrations create the Identity tables and the initializer creates the Dapper business tables. Example for SQL Express:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=HvacComplyDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   }
   ```

6. In IIS Manager, add an application/site pointing to the publish folder. Create an application pool with **.NET CLR version: No Managed Code** and **Managed pipeline mode: Integrated**.
7. Give the application-pool identity access to the publish folder (Read & Execute; Modify only if you add file uploads/logs). For bootstrap, grant the identity access to the database and permission to create/alter the Identity schema and Dapper tables. After initialization, reduce it to runtime least privilege: `db_datareader`, `db_datawriter`, and `EXECUTE` as needed, while retaining only the schema permissions required by your release process. Do not grant `sysadmin`.
8. Set `ASPNETCORE_ENVIRONMENT` to `Production`. Ensure the production connection string is not committed to GitHub.
9. Browse to the IIS site and use registration to create the first Admin account, then create technician accounts from the Team page.

For a local classroom demonstration, F5 / IIS Express is the simplest route. Full IIS deployment requires the .NET 10 ASP.NET Core Hosting Bundle and a SQL Server instance configured for the IIS application-pool identity.

## Important configuration files

- `appsettings.json`: database connection and non-development defaults
- `appsettings.Development.json`: enables seeded demo data
- `global.json`: pins the .NET 10 SDK feature band
- `Properties/launchSettings.json`: Visual Studio launch profiles
- `Properties/PublishProfiles/IISFolder.pubxml`: folder publish profile
- `web.config`: IIS ASP.NET Core Module configuration

## Security / production checklist

- Set a private production connection string through environment variables or user-secrets/secure deployment configuration; do not commit production secrets.
- Use HTTPS and a trusted certificate.
- Set strong Identity passwords and configure email confirmation/password reset delivery before exposing public registration.
- Review company-level authorization and grant only the permissions required for your deployment.


## Replace your existing HVACComply-Web-Project repository

The PowerShell script supplied with this deliverable targets your previously confirmed local folders and repository. It preserves `.git` and the existing Git history, replaces the old files, and uses the required commit message `D4 submission 3 Dec 26`.

- New source folder: `U:\5th-Semester\Web Development\Sem- Project\HvacComplyWeb_MVC_NET10_EXTENDED\HvacComplyWeb`
- Existing local Git working folder: `U:\5th-Semester\Web Development\Sem-Project\HVAC-Comply-MVC-Minimal\HVAC-Comply-MVC-Minimal`
- Target remote: `https://github.com/Umar-Gulzar-2/HVACComply-Web-Project.git`

Run `deployment\Replace-HVACComply-Web-Project.ps1` from an elevated or normal PowerShell window with Git installed. The script verifies the remote and source solution before deleting anything. It refuses to continue if the existing local Git working tree has uncommitted changes. Review the script before running it.

## Build and smoke test

This deliverable was source-reviewed and packaged in an environment without the .NET SDK or SQL Server, so a successful compile or live database test could not be run here. Install the .NET 10 SDK and SQL Server Express on Windows, then run the checklist in `docs/TEST-CHECKLIST.md`. The app initializes its Identity and business schemas on first start without inserting demo records.


# Extended architecture additions (D4)

## Generic repository
`Repositories/Interfaces/IRepository<T>.cs` defines reusable Dapper query, single-row and execute operations. `Repositories/Repository<T>.cs` implements it. `CompanyRepository` uses `IRepository<Company>`; project/equipment/service repositories retain specialized methods for joins and transactional workflows. This avoids an over-generalized repository for complex domain SQL.

## ViewComponents
- `DashboardStatsViewComponent` renders the four admin KPI cards.
- `ReviewNotificationViewComponent` renders the open-case count and links to the existing Attention review page.
No separate notification screen is created.

## Sessions
The Projects page stores the last status filter in ASP.NET Core Session. Returning to the Catalog restores the last selected filter for that browser session. Session middleware uses in-memory distributed storage for local single-instance deployment. For a multi-instance Azure deployment, configure a shared distributed session store (for example Azure Cache for Redis) or avoid relying on session affinity.

## SignalR review updates
`ReviewHub` groups Admin connections by company. When an administrator resolves a case, `AttentionController` broadcasts a `ReviewUpdated` event. The existing `Views/Attention/Index.cshtml` receives the event and displays a toast. The existing review screen remains the notification destination; no extra notification page is added. The SignalR browser client is loaded from jsDelivr on that page, so the browser needs internet access for the CDN asset.

For Azure scale-out, set `Azure:SignalR:ConnectionString` in App Service Configuration to an Azure SignalR Service connection string. Without it, the app uses its own SignalR endpoint (suitable for local IIS/single instance).

## In-memory cache
The dashboard aggregates company, projects, equipment, service records, open cases and technician counts. `IMemoryCache` stores the composed dashboard model per company for 30 seconds. It is a short-lived performance cache, not permanent storage; updates can take up to 30 seconds to be reflected on the dashboard.

## Authorization roles
- `Admin`: manage company resources and technician accounts, export service records, and resolve attention cases.
- `Technician`: access field workflow, install units, submit service visits, view records and review queue, and manage their own profile/password.
- Both roles are authenticated and company-scoped. A technician cannot call admin-only CRUD endpoints merely by manually entering their URLs.

## Admin dashboard design
The admin-only Dashboard view has a modern AdminLTE-inspired management layout with a dark sidebar, KPI cards, operations overview, review queue, quick actions, and recent activity. The technician dashboard and existing teal field-work UI are kept separate and unchanged.

# IIS local deployment (Windows)

1. Install the **.NET 10 SDK** and the **.NET 10 ASP.NET Core Hosting Bundle** on the IIS machine.
2. Open Windows Features → Internet Information Services and enable Web Management Tools, World Wide Web Services, Application Development Features → ASP.NET (not required for ASP.NET Core), and Common HTTP Features. ASP.NET Core is hosted by the ASP.NET Core Module installed by the Hosting Bundle.
3. Ensure SQL Server Express/Developer is installed. Use SQL Server Express/Developer with a dedicated database login or Windows identity; do not use LocalDB for a normal IIS application-pool identity.
4. Open PowerShell and change to the project folder:

   ```powershell
   cd "U:\5th-Semester\Web Development\Sem- Project\HvacComplyWeb_MVC_NET10_EXTENDED\HvacComplyWeb"
   dotnet restore .\HvacComply.Web.sln
   dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish
   ```

5. Create the IIS folder `C:\inetpub\wwwroot\HvacComply`. Copy the contents of the `publish` folder into it.
6. Open IIS Manager → Application Pools → Add Application Pool. Name it `HvacComplyPool`, choose **No Managed Code**, and use Integrated pipeline.
7. Right-click Sites → Add Website. Set Site name `HvacComply`, physical path `C:\inetpub\wwwroot\HvacComply`, application pool `HvacComplyPool`, and bind to a free port such as `8085` for local testing.
8. Give the app pool identity Modify permission only where required (normally the app folder if the app must write files; avoid broad permissions).
9. Set the production SQL connection string outside source control. In IIS Configuration Editor or system environment variables, configure `ConnectionStrings__DefaultConnection`. Use a SQL Server database reachable by the IIS server and grant the app identity/login least-privilege access.
10. Start the site and browse `http://localhost:8085`. Configure HTTPS binding and a trusted certificate before non-local use.
11. For SignalR through IIS, enable WebSocket Protocol in Windows Features → IIS → World Wide Web Services → Application Development Features, then recycle the app pool.

## Azure deployment (Azure App Service + Azure SQL)

1. Create an Azure SQL logical server and SQL database (for example `HvacComplyDb`). Configure firewall access for the App Service outbound IPs or use private networking.
2. Create an Azure App Service (Windows) with the .NET 10 runtime stack. Choose an App Service plan that supports WebSockets.
3. In Azure SQL Query Editor/SSMS, create the business tables using `Database/Schema.sql`. The Identity EF Core schema is initialized by the app's database initializer on first start; ensure the configured SQL identity can create/alter the required Identity tables, or apply equivalent EF migrations/schema provisioning as part of release.
4. In App Service → Configuration → Application settings, set `ASPNETCORE_ENVIRONMENT=Production` and any required settings. In Connection strings, add `DefaultConnection` with the Azure SQL connection string. Prefer Managed Identity for Azure SQL where configured; otherwise store credentials in Key Vault and reference them from App Service settings.
5. Set `Azure:SignalR:ConnectionString` (App Service setting key `Azure__SignalR__ConnectionString`) to an Azure SignalR Service connection string if the app will scale beyond one instance. The project uses Azure SignalR Service when this value is present.
6. Deploy from Visual Studio: right-click `HvacComply.Web` → Publish → Azure → Azure App Service (Windows) → select/create the app → Publish. Or use the Azure App Service deployment center/GitHub Actions after configuring secrets.
7. In App Service → Configuration → General settings, enable WebSockets if using the app's self-hosted SignalR endpoint. With Azure SignalR Service, configure its allowed origins and connection string securely.
8. Configure HTTPS-only, a custom domain/certificate if needed, Application Insights, backups, and health monitoring.
9. Verify login, Admin/Technician authorization, CRUD, AJAX, SignalR review toast, session filter, and cache behavior on the deployed site.
10. Keep secrets out of `appsettings.json` and GitHub. Use App Service settings/Key Vault. Never enable demo account seeding in production.

Azure deployment requires an Azure subscription and Azure SQL/App Service resources; the project ZIP does not provision paid Azure resources automatically.
