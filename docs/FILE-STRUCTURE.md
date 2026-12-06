# HVAC Comply MVC .NET 10 – file structure and technology map

```text
HvacComplyWeb/
├── Controllers/                 # MVC request handling and role-protected actions
├── Data/                        # EF Core Identity context, Dapper connection factory, DB initialization
├── Database/                    # SQL Server business schema and development seed data
├── Hubs/ReviewHub.cs            # SignalR hub; company-scoped Admin group
├── Models/                      # One class per file: ApplicationUser, Company, Project, AcModel, etc.
├── ViewModels/                  # One view model per file for form/page-specific data
├── Repositories/
│   ├── Interfaces/              # IRepository<T> and domain-specific repository contracts
│   ├── Repository.cs            # Generic Dapper repository implementation
│   ├── CompanyRepository.cs     # Uses IRepository<Company> as a real generic-repository consumer
│   ├── ProjectRepository.cs     # Project CRUD and transactional dependent deletion
│   ├── EquipmentRepository.cs   # AC model/unit CRUD and equipment queries
│   ├── ServiceRecordRepository.cs
│   └── AttentionRepository.cs
├── Services/                    # Report service and application services
├── ViewComponents/              # Reusable dashboard statistics and review notification UI
├── Views/
│   ├── Shared/Components/       # ViewComponent Razor templates
│   ├── Dashboard/Index.cshtml   # Admin dashboard template; technician screen unchanged
│   ├── Attention/Index.cshtml   # Existing review screen receives SignalR live updates
│   └── ...                      # Account, Projects, Equipment, Team, Records, Service, etc.
├── wwwroot/css/site.css         # Original role styling + admin-only dashboard template styles
├── wwwroot/js/site.js           # AJAX/fetch form actions
├── Program.cs                   # DI, Identity, session, cache, SignalR, middleware and routing
├── appsettings*.json            # Local and environment configuration
├── web.config                   # IIS ASP.NET Core Module configuration
└── HvacComply.Web.sln           # Visual Studio solution
```

## Where the requested topics are applied

| Topic | Actual use in this project | Main files |
|---|---|---|
| ASP.NET Core MVC | Controllers handle HTTP requests; Razor views render the pages; view models carry form/page data. | `Controllers/`, `Models/`, `ViewModels/`, `Views/` |
| ASP.NET Core Identity | Login, registration, logout, password changes, lockout, cookie authentication, Identity users and roles. | `AccountController.cs`, `ApplicationUser.cs`, `ApplicationDbContext.cs`, `Program.cs` |
| Authorization | `Admin` can manage team, projects, models, company settings, export and resolve cases. `Technician` can view own workspace/history, log service visits, install units, and view the review queue; technician cannot administer company records or resolve cases. CompanyId filters tenant data. | Controller `[Authorize]` attributes, `BaseController`, custom claims factory |
| Dapper | Business SQL queries and writes. | `Repositories/` |
| Generic repository | `IRepository<T>` defines generic query/single/execute methods; `Repository<T>` implements them with Dapper; `CompanyRepository` consumes `IRepository<Company>`. | `Repositories/Interfaces/IRepository.cs`, `Repositories/Repository.cs`, `Repositories/CompanyRepository.cs` |
| Domain repositories | Complex domain-specific queries and transactions remain in focused repositories rather than forcing all SQL into a generic abstraction. | `IProjectRepository`, `ProjectRepository`, `IEquipmentRepository`, `EquipmentRepository`, etc. |
| Dependency Injection | Generic and domain repositories, services, connection factory, Identity, cache, and SignalR are registered in the service container. | `Program.cs` |
| AJAX | Existing fetch-based create/update/delete/status actions; forms return JSON for asynchronous submissions. | `wwwroot/js/site.js`, CRUD controllers and views |
| ViewComponents | Dashboard stat cards and review-queue notification summary are reusable server-rendered components. | `ViewComponents/`, `Views/Shared/Components/` |
| Sessions | Remembers the last selected Projects status filter (`all`, `active`, `inactive`) for the current browser session. | `ProjectsController.Index`, `Program.cs` |
| SignalR | Admins in the same company receive live review-queue update toasts on the existing Attention/Review screen when a case is resolved. No separate notification page is added. | `Hubs/ReviewHub.cs`, `AttentionController.cs`, `Views/Attention/Index.cshtml` |
| In-memory cache | Dashboard company metrics/recent records are cached per company for 30 seconds to avoid repeating several dashboard queries on every request. | `DashboardController.cs`, `Program.cs` |
| Layout sections | Optional `Styles` and `Scripts` sections let individual views add page-specific assets. | `Views/Shared/_Layout.cshtml` |
| IIS local deployment | Publish profile and ASP.NET Core Module web.config. | `Properties/PublishProfiles/IISFolder.pubxml`, `web.config` |
| Azure | App Service + Azure SQL configuration; optional Azure SignalR Service when `Azure:SignalR:ConnectionString` is configured. | `README.md`, `Program.cs`, `HvacComply.Web.csproj` |
| Admin dashboard UI | Admin-only modern AdminLTE-inspired dashboard; technician workspace retains its existing teal design. | `Views/Dashboard/Index.cshtml`, `wwwroot/css/site.css` |

## Role access matrix

| Feature | Admin | Technician |
|---|---:|---:|
| Admin dashboard | Yes | No |
| Technician workspace | No | Yes |
| Create/edit/delete technicians | Yes | No |
| Create/edit/delete projects | Yes | No |
| Create/edit/delete AC models | Yes | No |
| Install AC units | Yes (via admin UI where available) | Yes |
| Log service visits | Not the field workflow | Yes |
| View service records | All company records | Company records |
| Export company report | Yes | No |
| Review queue | View and resolve | View only |
| Company settings | Yes | No |
| Own profile/password | Yes | Yes |

All business repository reads/writes use the authenticated user's CompanyId. Do not rely on hiding navigation links alone; controller authorization is enforced server-side.
