# Windows / Visual Studio smoke-test checklist

## Prerequisites

- .NET 10 SDK (10.0.100 or a later 10.0 servicing SDK).
- Visual Studio 2026 18.0 or later with ASP.NET/web development support.
- SQL Server LocalDB installed and available as `(localdb)\MSSQLLocalDB`.

## First run

1. Open `HvacComply.Web.sln`.
2. Wait for NuGet restore.
3. Set `HvacComply.Web` as the startup project and choose the `HvacComply.Web` / Project launch profile.
4. Run with F5. The first startup creates ASP.NET Core Identity tables, Dapper business tables, roles and Development sample records.
5. Confirm the app opens at `https://localhost:7034` or the URL shown by Visual Studio.

## Demo accounts

Both use `Demo@12345` in Development:

- Admin: `marcus@summitcommercial.example`
- Technician: `james.rivera@summitcommercial.example`

`angela.brooks@summitcommercial.example` is an intentionally inactive technician and should not be able to sign in.

## Admin checks

- Sign in as Marcus; confirm owner workspace, metrics and review-case banner appear.
- Open Catalog; filter job sites, add a site, edit it and deactivate/reactivate it.
- Open AC Models; add a model and deactivate/reactivate a model.
- Open Technicians; add a technician and deactivate/reactivate a technician.
- Open Attention; resolve an open case and confirm it leaves the Open filter.
- Open Company settings; update and save a company field.
- Open Profile; update name/phone, change password, then sign out and back in.
- Open Service history; filter by type/search and download the report.

## Technician checks

- Sign in as James; confirm teal field workspace and technician actions appear.
- Log a Maintenance visit against an active unit; confirm a new entry appears in Records and the unit detail history.
- Log a Refrigerant Service visit with a quantity; verify the added amount is shown in history.
- Install a unit from an active job site and AC model; confirm the unit receives a new HVAC year/sequence number and an Installation history record.
- Log a Replacement visit; verify the old unit becomes inactive and the flow opens the new-unit installation form.
- Confirm technician cannot open Admin-only Catalog, Team or Company settings.

## Responsive / validation checks

- Resize browser to mobile width; confirm navigation/content/cards remain usable and the bottom navigation appears.
- Submit required forms with missing values; confirm validation prevents saving.
- Open the service form, change job site, and confirm the unit dropdown refreshes through AJAX.
- Test inactive account sign-in and a wrong password.

## IIS local deployment checks

1. Install the .NET 10 ASP.NET Core Hosting Bundle.
2. Publish with `dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish`.
3. Configure IIS and SQL Server Express/SQL Server connection string as described in README. Do not use LocalDB for a normal IIS app-pool deployment.
4. Set `ASPNETCORE_ENVIRONMENT=Production` and verify demo seeding is off.
5. Browse to the local IIS site, register a new company owner, and add a technician.

## Administrator CRUD regression checks

Sign in as `marcus@summitcommercial.example` (Development seed password: `Demo@12345`).

### Technicians
- [ ] Open Technicians and create a technician with an email, temporary password and optional EPA details.
- [ ] Edit the technician name, email, phone and EPA fields; save and verify the roster updates.
- [ ] Deactivate and reactivate the technician; verify inactive users cannot sign in.
- [ ] Permanently delete a test technician; verify the account disappears and historical service records still show the saved technician name.
- [ ] Verify a technician-role account cannot access `/Team/Edit`, `/Team/Delete`, or other admin CRUD routes.

### AC models
- [ ] Create an AC model; verify it appears in AC Models.
- [ ] Edit its manufacturer, model, equipment type and capacity; verify changes are saved.
- [ ] Deactivate/reactivate a model.
- [ ] For a test model with no installed units, permanently delete it and verify it is removed.
- [ ] In a disposable test database only, test deleting a model with installed units; confirm its units, service records and related attention cases are also removed.

### Projects / job sites
- [ ] Create a project; edit its name, address and contact; verify changes.
- [ ] Deactivate/reactivate a project.
- [ ] For a project with no units, permanently delete it.
- [ ] In a disposable test database only, delete a project with installed units; confirm its units, service records and related attention cases are removed.

**Destructive-delete note:** project and AC model deletion is a permanent cascade. Never use real compliance records for delete testing. Use a disposable local database and sample records. Technician deletion does not delete historical service-record text; it clears the Identity account reference only.


## D4 architecture checks
- [ ] Confirm `IRepository<Company>` is injected into `CompanyRepository` and company queries work.
- [ ] Open Projects, change status filter to Active, navigate away and return; session restores the last filter.
- [ ] Open dashboard twice within 30 seconds; dashboard data uses the per-company memory cache. Wait 30 seconds and reload to verify expiry.
- [ ] Open Attention in two Admin browser sessions for the same company. Resolve a case in one; the other receives a SignalR toast without opening a separate notification page.
- [ ] Verify ReviewNotification component links to the existing Attention page and displays open count.
- [ ] Verify admin dashboard has dark management sidebar and KPI/operations panels. Verify technician dashboard retains the original teal field layout.
- [ ] Verify Admin can manage technicians/projects/AC models and Technician receives HTTP 403/AccessDenied for those endpoints.
- [ ] Verify company A users cannot access company B records by changing route IDs.
