# HVAC Comply MVC file structure and feature map

```text
HvacComplyWeb/
├── Controllers/
│   ├── AccountController.cs       # Identity login, registration, logout, access denied
│   ├── DashboardController.cs     # Role-aware administrator and technician dashboards
│   ├── ProjectsController.cs     # Job site CRUD, activate/deactivate and dependent delete
│   ├── EquipmentController.cs    # AC model CRUD, AJAX unit lookup, first-time install
│   ├── ServiceController.cs      # Technician service visit and replacement workflow
│   ├── RecordsController.cs      # Search/filter history and admin report export
│   ├── AttentionController.cs    # Review queue and admin resolution
│   ├── TeamController.cs         # Identity technician CRUD, activation and historical-record detachment
│   ├── CompanyController.cs      # Company settings
│   ├── ProfileController.cs      # Profile, EPA fields, change password
│   ├── UnitsController.cs        # Appliance detail and service history
│   ├── HomeController.cs         # Root redirect and error page
│   └── BaseController.cs         # Current user/company claim helpers
├── Data/
│   ├── ApplicationDbContext.cs                # EF Core Identity DbContext
│   ├── ApplicationUserClaimsPrincipalFactory.cs # Custom full-name/company claims
│   ├── DatabaseInitializer.cs                  # Creates Identity schema, roles and dev seed
│   ├── IDbConnectionFactory.cs                  # SQL connection factory contract
│   └── SqlConnectionFactory.cs                  # SQL Server connection implementation
├── Database/
│   ├── Schema.sql                 # Dapper business-table schema
│   └── Seed.sql                   # Original sample company/sites/models/units/history/cases
├── Models/
│   ├── ApplicationUser.cs         # Identity user extended with company/role/technician data
│   └── Entities.cs                # Company, Project, AcModel, AcUnit, ServiceRecord, etc.
├── Repositories/
│   ├── Interfaces/
│   │   ├── IRepository.cs         # Generic CRUD contract
│   │   └── I*Repository.cs        # Domain-specific repository contracts
│   ├── Repository.cs              # Generic Dapper CRUD base class
│   ├── CompanyRepository.cs       # Dapper company queries
│   ├── ProjectRepository.cs       # Dapper job-site CRUD and dependent-data deletion
│   ├── EquipmentRepository.cs     # Dapper AC model CRUD and appliance queries
│   ├── ServiceRecordRepository.cs # Dapper history queries
│   └── AttentionRepository.cs    # Dapper review-queue queries
├── Hubs/
│   └── CompanyNotificationHub.cs  # Authenticated, company-scoped SignalR hub
├── ViewComponents/
│   └── NotificationsViewComponent.cs # Cached open-attention count for shared navbar
├── Views/Shared/Components/Notifications/Default.cshtml # Notification badge component UI
├── Services/
│   ├── IReportService.cs          # Report service contract
│   └── ReportService.cs           # Company service-history export formatter
├── ViewModels/                    # Form and page-specific view models
├── Views/
│   ├── Account/                   # Login, register, access-denied
│   ├── Dashboard/                 # Admin/technician role-aware home
│   ├── Projects/                  # Job site list, create/edit form, permanent delete
│   ├── Equipment/                 # AC model list/edit form and unit installation
│   ├── Service/                   # Service visit form
│   ├── Records/                   # Service history and export link
│   ├── Attention/                 # Open/resolved case review
│   ├── Team/                      # Technician roster, create/edit forms, permanent delete
│   ├── Company/                   # Company settings
│   ├── Profile/                   # User profile and password form
│   ├── Units/                     # Appliance details/history
│   ├── Shared/_Layout.cshtml      # Shared application shell, nav, footer, section slots
│   ├── _ViewImports.cshtml        # Shared namespaces and MVC tag helpers
│   └── _ViewStart.cshtml          # Sets the shared layout for views
├── wwwroot/
│   ├── css/site.css               # Navy admin + teal technician visual theme
│   ├── js/site.js                 # Fetch/AJAX, SignalR notification badge, local filtering
│   └── images/logo-mark.png       # Logo from uploaded source project
├── Properties/
│   ├── launchSettings.json        # Visual Studio / IIS Express profiles
│   └── PublishProfiles/IISFolder.pubxml # IIS folder publish profile
├── Program.cs                     # DI, Identity, cache, session, SignalR, routing, middleware
├── appsettings.json               # LocalDB connection and production-safe defaults
├── appsettings.Development.json   # Development sample seeding
├── global.json                    # Pins .NET SDK 10.0.100
├── web.config                     # IIS ASP.NET Core Module V2 configuration
├── HvacComply.Web.csproj          # .NET 10 and package references
└── HvacComply.Web.sln             # Visual Studio solution
```

## Where each requested technology is applied

| Requirement | Implementation |
|---|---|
| C# ASP.NET Core MVC | Controllers, Models, Razor views, `Program.cs` |
| Built-in Identity login | `AccountController`, `ApplicationUser`, `ApplicationDbContext`, Identity managers and cookie auth |
| Customized Identity | `ApplicationUser` fields: FullName, CompanyId, IsActive and EPA 608 details; custom claims factory; Admin/Technician roles |
| Dapper | Repositories execute SQL against business tables |
| Repository pattern | Domain interfaces in `Repositories/Interfaces` and implementations in `Repositories` |
| Generic Repository | `IRepository<T>` and Dapper `Repository<T>` base class; domain repositories inherit from it |
| View Components | `ViewComponents/NotificationsViewComponent.cs` and its shared Razor view; invoked in `_Layout.cshtml` |
| Sessions | `AddSession` / `UseSession` in `Program.cs`; `LastProjectId` used by `ServiceController`, `ProjectsController`, and `EquipmentController` |
| SignalR | `Hubs/CompanyNotificationHub.cs`; service-save and attention-resolve events; browser client in `wwwroot/js/site.js` |
| In-memory cache | `IMemoryCache` in notification View Component; 20-second company-specific open-case count; invalidated on resolve |
| Azure | Optional Azure SignalR Service via `Microsoft.Azure.SignalR`; Azure App Service and Azure SQL setup in `docs/AZURE-DEPLOYMENT.md` |
| Dependency injection | `Program.cs` registrations for connection factory, repositories, claims factory and report service |
| AJAX | `wwwroot/js/site.js`, project/model/team forms, status/resolve actions and project-to-unit selector |
| Layout sections | `Views/Shared/_Layout.cshtml` includes optional `Styles` and `Scripts` sections; service view uses `Scripts` |
| Local IIS deployment | `web.config`, `IISFolder.pubxml`, and README deployment steps |

Identity's own user/role storage is handled through EF Core, as recommended for ASP.NET Core Identity. The HVAC business data remains in SQL Server and is queried with Dapper repositories.

## Administrator CRUD locations

- **Technicians:** `Controllers/TeamController.cs` uses ASP.NET Core `UserManager<ApplicationUser>` for create, edit, deactivate/reactivate, and permanent Identity deletion. `IServiceRecordRepository.ClearTechnicianReferenceAsync` keeps the historic technician name in the service record while removing the account ID reference.
- **AC models:** `Controllers/EquipmentController.cs` calls `IEquipmentRepository`; its Dapper implementation updates and permanently deletes a model. The delete runs in a SQL transaction and deletes associated installed units, service records, and attention cases.
- **Projects:** `Controllers/ProjectsController.cs` calls `IProjectRepository`; its Dapper implementation updates and permanently deletes a project. The delete runs in a SQL transaction and deletes its associated units, service records, and attention cases.
- **Management UI:** `Views/Team/Index.cshtml`, `Views/Team/Edit.cshtml`, `Views/Equipment/Models.cshtml`, `Views/Equipment/ModelForm.cshtml`, and `Views/Projects/Index.cshtml` expose these controls. Destructive buttons use Fetch/AJAX in `wwwroot/js/site.js` and antiforgery tokens.


See also `ARCHITECTURE-MAP.md` and `AZURE-DEPLOYMENT.md` for the expanded feature mapping and cloud configuration.
