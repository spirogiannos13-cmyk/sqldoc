# SQL Doctor

SQL Doctor is a Windows desktop application for monitoring, diagnosing, and understanding Microsoft SQL Server environments.

## Current milestone: UI foundation

The first milestone establishes the visual direction and the main dashboard using sample data only.

### Technology
- C# / .NET 10
- WPF
- No third-party UI dependencies in the initial shell

### Run
Open `src/SqlDoctor.App/SqlDoctor.App.csproj` in Visual Studio 2026 or run:

```powershell
dotnet run --project .\src\SqlDoctor.App\SqlDoctor.App.csproj
```

### Current UI
- Dark database-operations theme
- Navigation shell for the planned modules
- Environment overview and health score
- Performance and resource panels
- Monitored server list and recent findings

All dashboard values are illustrative mock data. No SQL Server connection or diagnostic query is executed yet.
