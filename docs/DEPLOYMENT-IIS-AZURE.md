# HVAC Comply .NET 10 – IIS local and Azure deployment

## A. Run locally from Visual Studio first

1. Install .NET 10 SDK and SQL Server LocalDB.
2. Open `HvacComply.Web.sln` from the `HvacComplyWeb` folder.
3. Restore NuGet packages.
4. Keep the Development launch profile selected and press F5.
5. Development enables sample data and demo accounts. Demo password: `Demo@12345`.

## B. Full local IIS deployment on your Windows PC

### 1. Install IIS prerequisites

1. Open **Turn Windows features on or off**.
2. Enable **Internet Information Services** → **Web Management Tools** → **IIS Management Console**.
3. Enable **World Wide Web Services** → **Common HTTP Features** and **Application Development Features** → **WebSocket Protocol**.
4. Install the **.NET 10 ASP.NET Core Hosting Bundle**. Restart IIS (or Windows) after installation.
5. Ensure SQL Server Express/Developer is installed. LocalDB is appropriate for F5 under your user account, but is not recommended for a normal IIS app-pool identity.

### 2. Publish using your exact project path

Open PowerShell and run:

```powershell
cd "U:\5th-Semester\Web Development\Sem- Project\HvacComplyWeb_MVC_NET10_EXTENDED\HvacComplyWeb"
dotnet --list-sdks
dotnet restore .\HvacComply.Web.sln
dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish
```

The installed SDK should include .NET 10. The included `global.json` requests SDK 10.0.400 with latest-patch roll-forward, so 10.0.401 is accepted.

### 3. Configure SQL Server for IIS

1. Create an empty database named `HvacComplyDb` on your SQL Server Express/Developer instance.
2. For example, the connection string for SQL Express is:

```text
Server=.\SQLEXPRESS;Database=HvacComplyDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

3. The app initializes Identity tables and executes `Database/Schema.sql` on startup. The IIS application-pool identity therefore needs database/schema creation rights on first startup. For a classroom local test, grant `db_owner` on this application database to `IIS AppPool\HvacComplyPool`; after schema initialization, reduce permissions to the minimum required for the app's runtime operations.
4. Do not point a normal IIS application pool at your personal `(localdb)\MSSQLLocalDB` instance; LocalDB is user-profile scoped and commonly fails under IIS app-pool identities.

### 4. Create the IIS website

1. Create `C:\inetpub\wwwroot\HvacComply`.
2. Copy the **contents** of the published `publish` folder into `C:\inetpub\wwwroot\HvacComply`.
3. Open **IIS Manager** → **Application Pools** → **Add Application Pool**.
4. Name it `HvacComplyPool`; choose **No Managed Code** and Integrated pipeline.
5. Right-click **Sites** → **Add Website**.
6. Site name: `HvacComply`; physical path: `C:\inetpub\wwwroot\HvacComply`; application pool: `HvacComplyPool`; binding: HTTP port `8085` for local testing.
7. Set the environment variable `ASPNETCORE_ENVIRONMENT=Production` for the app/site and configure `ConnectionStrings__DefaultConnection` with the SQL Server connection string. Do not put production credentials in source-controlled JSON.
8. Set `DemoSeed__Enabled=false` in Production. Public registration creates a new company Admin account; the demo seed password is for local Development only.
9. Start the site and open `http://localhost:8085`.
10. Configure HTTPS binding and a trusted certificate before any non-local use.
11. For the built-in SignalR endpoint, ensure IIS WebSocket Protocol is enabled and the CDN-hosted SignalR browser client can load. Recycle the app pool after changing IIS features.

## C. Azure deployment (Azure App Service + Azure SQL)

1. Create an Azure SQL logical server and database `HvacComplyDb`. Configure firewall/private networking so the App Service can connect.
2. Create an **Azure App Service (Windows)** using the .NET 10 runtime stack. Use an App Service plan appropriate for the workload.
3. Configure the Azure SQL connection string. Prefer App Service Managed Identity with an appropriately created contained database user; otherwise store credentials in Key Vault and reference them from App Service configuration.
4. In App Service → **Configuration**, add:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `DemoSeed__Enabled` = `false`
   - `ConnectionStrings__DefaultConnection` = Azure SQL connection string (or use the Connection strings section)
5. The app startup creates Identity tables and executes the business schema script. Ensure the database identity has the required initial schema permissions, or provision the Identity schema and business schema through a controlled deployment process before the app starts.
6. Create an **Azure SignalR Service** resource if the app will run across multiple App Service instances. Add App Service setting `Azure__SignalR__ConnectionString` with the SignalR service connection string. The project switches to Azure SignalR Service when this setting is present. Keep the key secret; use Key Vault references where possible.
7. Publish from Visual Studio: right-click `HvacComply.Web` → **Publish** → **Azure** → **Azure App Service (Windows)** → select/create the app → **Publish**.
8. Alternatively, configure Deployment Center/GitHub Actions to publish the `HvacComply.Web.csproj` project. Store publish credentials and secrets as GitHub/Azure secrets, never in the repository.
9. Enable HTTPS-only, configure a custom domain/certificate if needed, and enable Application Insights/logging/backups.
10. Test login, Admin/Technician role restrictions, CRUD, AJAX forms, the existing Attention review screen's SignalR toast, session filter, and dashboard cache.

Azure resources require an Azure subscription and may incur charges. The ZIP contains the application and deployment guide; it does not create Azure resources automatically.
