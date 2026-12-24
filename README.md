# SQL Doctor

SQL Doctor is a Windows desktop application for monitoring, diagnosing, and understanding Microsoft SQL Server environments.

## Current milestone: UI foundation

The current branch establishes the initial WPF shell and a mock-data Server Management workflow.

### Technology
- C# / .NET 10
- WPF
- No third-party UI dependencies in the initial shell

### Run
Open `src/SqlDoctor.App/SqlDoctor.App.csproj` in Visual Studio 2026 or run:

```powershell
dotnet run --project .\src\SqlDoctor.App\SqlDoctor.App.csproj
```

### Implemented UI
- Dark database-operations theme
- Dashboard with sample health and performance metrics
- Sidebar navigation between Dashboard and Servers
- Server Management list with search
- Add SQL Server dialog with display name, host, instance, port, environment, and authentication selection
- Automatic discovery of visible SQL Server instances on the local network using Microsoft.Data.SqlClient / SQL Server Browser
- Manual server-name entry remains available when discovery returns no results
- Demo Test Connection feedback
- Add, edit, and remove server entries in the current app session

### Important
All server entries and dashboard values are illustrative in-memory demo data. The server discovery list uses SQL Server Browser enumeration and may be incomplete. SQL Server Browser must be reachable (UDP 1434) and enabled on the relevant servers; firewall or network segmentation can prevent discovery. Discovery does not authenticate to SQL Server. The Test Connection action still does not open a database connection. Credentials are not persisted. Real SQL Server connectivity, secure credential storage, and diagnostics are planned for later milestones.
