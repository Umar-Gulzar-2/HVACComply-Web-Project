# Azure deployment notes

The project remains runnable locally with SQL Server LocalDB. Azure integration is optional and is activated by configuration; no Azure subscription, SQL database, SignalR resource, or credentials are bundled in the ZIP.

## Azure services used / supported

1. **Azure App Service (Windows):** hosts the ASP.NET Core MVC application.
2. **Azure SQL Database:** stores Identity tables and HVAC business tables.
3. **Azure SignalR Service:** optional scale-out transport for the existing company notification hub. It is enabled when `Azure__SignalR__ConnectionString` is set.
4. **App Service application settings:** keep production connection strings and service keys outside source control.

## Configuration

Set these Application Settings in the App Service Configuration page:

- `ASPNETCORE_ENVIRONMENT` = `Production`
- `ConnectionStrings__DefaultConnection` = Azure SQL connection string
- `Azure__SignalR__ConnectionString` = Azure SignalR Service connection string (optional for a single-instance deployment)
- `DemoSeed__Enabled` = `false`

Use a SQL login or managed identity configured for Azure SQL. If using managed identity, configure the SQL database user and connection-string authentication accordingly. The first startup initializer creates the Identity/business schema, so provision the database and permissions before first startup. Do not commit credentials to `appsettings.json` or Git.

## Publish from Visual Studio / CLI

1. Create an Azure App Service for .NET 10 (Windows) and an Azure SQL Database.
2. Configure the application settings above.
3. Publish from Visual Studio using **Publish → Azure → Azure App Service (Windows)**, sign in, select the existing App Service, and publish.
4. Alternatively publish to a folder with:

   ```powershell
   dotnet publish .\HvacComply.Web.csproj -c Release -o .\publish
   ```

   Then deploy the folder using your approved App Service deployment method (Zip Deploy / Deployment Center).
5. If using Azure SignalR Service, create the resource, copy its connection string into the App Service setting `Azure__SignalR__ConnectionString`, and restart the App Service.
6. Register the first company administrator in Production. Development demo accounts are not seeded in Production.

## Azure SignalR behavior

- Local development uses the built-in ASP.NET Core SignalR transport.
- When `Azure__SignalR__ConnectionString` is present, `Program.cs` enables the Azure SignalR Service backplane.
- Notifications are scoped to the company group derived from the signed-in user's `company_id` claim.

## Important

Azure resources are not created automatically by this project. The user/organization must provision Azure App Service, Azure SQL Database, and (optionally) Azure SignalR Service, then configure their secrets securely. Azure Key Vault can be used by the deployment to manage secrets, but it is not wired as a required dependency in this starter project.
