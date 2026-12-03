# HVAC Comply — ASP.NET Core MVC

A web MVC conversion of the uploaded HVAC Comply Expo/React Native app. The web version keeps the original visual language (deep navy administrator workspace, teal technician workspace, slate background, rounded white cards, amber review states, and the supplied HVAC Comply mark) and turns the preview data into persisted SQL Server data.

## Stack

- .NET 10 / ASP.NET Core MVC and Razor views
- ASP.NET Core Identity with a custom `ApplicationUser` and `Admin` / `Technician` roles
- EF Core SQL Server provider for Identity's built-in user, role, cookie, and password store
- Dapper for application data repositories (companies, job sites, AC models, appliances, service records, attention cases)
- Repository interfaces + implementations and constructor dependency injection
- Fetch/AJAX for project and AC model creation/updates/deletion, technician creation/updates/deletion, status updates, case resolution, and dynamic project-to-unit selection
- SQL Server LocalDB as the local Visual Studio connection
- IIS folder publish profile and `web.config`

.NET 10 is the Long Term Support (LTS) target for this project and is appropriate for the Visual Studio version used in this setup.

## Open and run in Visual Studio

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Visual Studio 2026 version 18.0 or later supports .NET 10, so your previously reported Visual Studio 18.10.3 is suitable.
2. Extract this ZIP to a normal folder, for example `C:\Projects\HvacComplyWeb`.
3. Open `HvacComply.Web.sln` in Visual Studio.
4. Let NuGet restore packages. The first run needs internet access to download Dapper and the Microsoft Identity/EF packages.
5. Make sure SQL Server LocalDB is installed. Visual Studio installations commonly include it, but it is a separate optional SQL component. The default connection string is in `appsettings.json`.
6. Press F5 or Ctrl+F5. On first start the app creates the Identity schema, creates the Dapper business tables, and seeds the demo data in Development.
7. Browse to `https://localhost:7034` if the browser does not open automatically.

### Demo logins (Development only)

Both demo logins use password `Demo@12345`:

| Workspace | Email | Role |
|---|---|---|
| Administrator | `marcus@summitcommercial.example` | Admin |
| Technician | `james.rivera@summitcommercial.example` | Technician |

Other seeded technician accounts are `priya.nair@summitcommercial.example`, `tom.becker@summitcommercial.example`, and `angela.brooks@summitcommercial.example`. Angela is seeded inactive to demonstrate that inactive accounts cannot sign in.

Demo accounts and sample rows are created only when `ASPNETCORE_ENVIRONMENT=Development` because `DemoSeed:Enabled` is true in `appsettings.Development.json`. It is false in `appsettings.json` for production. Change the demo password before sharing the app outside your own machine. New company owners can register from the login page; administrators can create technician sign-ins from **Technicians → Add technician**.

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
- `Database/Seed.sql` loads the original demo company's sites, models, units, historical records, and attention cases in Development.
- To reset the demo database, stop the app and delete the `HvacComplyDb` LocalDB database using SQL Server Object Explorer or SSMS, then run the app again. This discards local changes.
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
5. For IIS, use SQL Server Express/SQL Server rather than LocalDB. Create an **empty** database named `HvacComplyDb`, then set the connection string in `appsettings.Production.json` or the IIS environment variable `ConnectionStrings__DefaultConnection`. On first startup, `EnsureCreated` creates the Identity tables in this empty database and the initializer creates the Dapper business tables. Do not create a non-empty database with unrelated tables before the app initializes. Example for SQL Express:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=HvacComplyDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   }
   ```

6. In IIS Manager, add an application/site pointing to the publish folder. Create an application pool with **.NET CLR version: No Managed Code** and **Managed pipeline mode: Integrated**.
7. Give the application-pool identity access to the publish folder (Read & Execute; Modify only if you add file uploads/logs). The app's first startup creates Identity/business tables, so its SQL login needs database/schema creation permission for initialization. After initialization, reduce permissions to the least privilege appropriate for your environment.
8. Set `ASPNETCORE_ENVIRONMENT` to `Production`. Demo sample accounts are disabled in Production. Ensure the production connection string is not committed to GitHub.
9. Browse to the IIS site. Register the first owner account, then create technician accounts from the Team page.

For a local classroom demonstration, F5 / IIS Express is the simplest route. Full IIS deployment requires the .NET 10 ASP.NET Core Hosting Bundle and a SQL Server instance configured for the IIS application-pool identity.

## Important configuration files

- `appsettings.json`: database connection and non-development defaults
- `appsettings.Development.json`: enables seeded demo data
- `global.json`: pins the .NET 10 SDK feature band
- `Properties/launchSettings.json`: Visual Studio launch profiles
- `Properties/PublishProfiles/IISFolder.pubxml`: folder publish profile
- `web.config`: IIS ASP.NET Core Module configuration

## Security / production checklist

- Disable `DemoSeed:Enabled` in every environment except Development.
- Set a private production connection string through environment variables or user-secrets/secure deployment configuration; do not commit production secrets.
- Use HTTPS and a trusted certificate.
- Set strong Identity passwords and configure email confirmation/password reset delivery before exposing public registration.
- Review company-level authorization and grant only the permissions required for your deployment.


## Replace the contents of your existing GitHub repository

The current target repository is `https://github.com/Umar-Gulzar-2/HVACComply-Web-Project`.

Use the included `replace_HVACComply_repo.ps1` script from the ZIP. It uses the existing local Git clone path supplied for this project, verifies the `origin` URL, refuses to overwrite uncommitted work, fast-forwards from `origin/main`, preserves `.git`, replaces the tracked project files, and pushes a normal commit (no force push). Review the script before running it. It assumes the old local clone is at:

`U:\5th-Semester\Web Development\Sem-Project\HVAC-Comply-MVC-Minimal\HVAC-Comply-MVC-Minimal`

and the new extracted source is at:

`U:\5th-Semester\Web Development\Sem-Project\HvacComplyWeb_MVC_NET10_CRUD\HvacComplyWeb`

If your folders are elsewhere, edit the two path variables at the top of the script. The commit message is `Deliverable 3 - HVAC Comply MVC .NET 10 CRUD + Generic Repository + SignalR + Azure - 03 December 2026`.


