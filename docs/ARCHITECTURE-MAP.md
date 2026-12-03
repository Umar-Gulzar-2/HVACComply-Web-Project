# HVAC Comply MVC - Architecture and Topic Map

## Existing application architecture

- **ASP.NET Core MVC:** `Controllers/`, `Models/`, `ViewModels/`, and `Views/`.
- **ASP.NET Core Identity:** `Data/ApplicationDbContext.cs`, `Models/ApplicationUser.cs`, `Controllers/AccountController.cs`, and Identity setup in `Program.cs`. Identity uses EF Core SQL Server as its supported user/role store.
- **Dapper:** business-data SQL queries in `Repositories/` and the SQL connection factory in `Data/`.
- **Repository pattern:** specific repository interfaces in `Repositories/Interfaces/` and implementations in `Repositories/`.
- **Generic Repository:** `Repositories/Interfaces/IRepository.cs` defines basic CRUD; `Repositories/Repository.cs` provides reusable Dapper CRUD. `ProjectRepository`, `EquipmentRepository`, `CompanyRepository`, `ServiceRecordRepository`, and `AttentionRepository` inherit from the generic base and add company-scoped/domain-specific queries. Controllers use the specialized interfaces so company scoping and transactional delete behavior remain explicit.
- **Dependency Injection:** registrations in `Program.cs`; repositories are scoped, the SQL connection factory is singleton, and cache/session/SignalR services are registered there.
- **AJAX:** `wwwroot/js/site.js` handles AJAX forms and POST actions with antiforgery tokens; service form project/unit selection uses an AJAX endpoint.
- **Layout sections:** `Views/Shared/_Layout.cshtml` exposes optional `Styles` and `Scripts` sections.
- **View Components:** `ViewComponents/NotificationsViewComponent.cs` supplies the shared open-attention notification count; its Razor UI is `Views/Shared/Components/Notifications/Default.cshtml`, invoked from `_Layout.cshtml`.
- **Sessions:** configured in `Program.cs`; `ProjectsController` stores `LastProjectId`, and `EquipmentController.Install` restores it as the default selected project.
- **SignalR:** `Hubs/CompanyNotificationHub.cs` authorizes connections and assigns them to a server-controlled company group using the authenticated `company_id` claim. A saved service record and resolved attention case broadcast `CompanyNotification` events. `wwwroot/js/site.js` updates the live notification badge.
- **In-memory cache:** `IMemoryCache` caches each company's open attention count for 20 seconds in `NotificationsViewComponent`; resolving a case invalidates the cache entry.
- **Azure readiness:** optional Azure SignalR Service integration is activated when `Azure__SignalR__ConnectionString` is configured. Azure App Service and Azure SQL deployment steps and environment-variable configuration are documented in `docs/AZURE-DEPLOYMENT.md`.
- **IIS:** `web.config` and `Properties/PublishProfiles/IISFolder.pubxml`; see `README.md`.

## Security and design notes

- Business controllers continue using company-scoped specialized repository methods. Do not expose unscoped generic repository methods directly from user-facing controllers.
- Generic repository table/key identifiers are validated and values are parameterized. Generic operations are infrastructure helpers; domain workflows should continue using specialized repository methods when company scoping, validation, or transactions are required.
- SignalR clients cannot choose their own company group. The hub derives the group from the authenticated claim.
- Session stores only a non-sensitive project identifier. Business records and identity data remain in SQL Server.
- In-memory cache is process-local and has a short TTL. For multi-instance Azure deployments, consider a distributed cache (for example Azure Managed Redis) if shared cache consistency becomes necessary.
