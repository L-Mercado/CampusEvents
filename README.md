# Campus Events Management System (CEMS)

COMP2052 Project 1 is a server-rendered ASP.NET Core MVC application. The public Events catalog lists published, upcoming events from SQL Server. Visitors can search by title or location, filter by category, and choose 10, 25, or 50 results per page. Published events also have a Details page.

[Open Campus Events on Azure](https://cems-web-l-mercado-win-hbeubbcfb5ekeeg9.brazilsouth-01.azurewebsites.net/Events)

## Prerequisites

- .NET 10 SDK
- Git
- SQL Server Express LocalDB on Windows, or an instructor-approved SQL Server endpoint
- VS Code with C# Dev Kit for the lesson walkthrough

## Run locally

Open the folder containing `CampusEvents.slnx` in VS Code. Run these commands in its terminal:

```powershell
dotnet restore
dotnet tool restore
dotnet user-secrets init --project src/CampusEvents
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True' --project src/CampusEvents
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
dotnet build
dotnet test
```

The connection example uses Windows LocalDB. For an instructor-approved SQL Server endpoint, set `DefaultConnection` in User Secrets with its approved settings. The tests use separate, disposable databases. LocalDB is the default for tests. To use an approved test server instead, configure `CEMS_TEST_SQLSERVER` with its `master` connection and an account authorized to create and drop the test databases.

Before the first Development run, set the four classroom account keys in the web project's User Secrets. Use two distinct local email addresses and two unique passwords that satisfy the app's Identity policy. In VS Code with C# Dev Kit, use **Manage User Secrets** on the web project, or run `dotnet user-secrets set '<key>' '<value>' --project src/CampusEvents` for each key.

- `SeedAccounts:Administrator:Email`
- `SeedAccounts:Administrator:Password`
- `SeedAccounts:Organizer:Email`
- `SeedAccounts:Organizer:Password`

Start the app with `dotnet run --project src/CampusEvents`. Development startup provisions both classroom accounts and seeds five sample events. Open the printed URL to browse Events, register a regular account, or sign in and visit **Participant Area**. Press **Ctrl+C** to stop the app.

Sign in with the Development Organizer account and choose **Organizer Events** to create drafts, edit owned drafts and published events, publish future drafts, or cancel published events before they start. The management list includes the Organizer's events across all statuses. Deleting a draft requires a separate confirmation. Cancelled events leave the public catalog and remain accessible at their direct Details URL.

To try Participant registration, sign in and open Details for an upcoming published event. The page shows capacity, current registrations, and remaining seats. Select **Register** when places are available. Use **My Registrations** to review your registrations and cancel before the scheduled start.

In **Organizer Events**, choose **View Registrations** to inspect current participants and remaining capacity for an owned event. The **Administration** dashboard provides cross-owner Event Oversight, Organizer membership controls, and Category Management. Cross-owner participant lists require both Organizer and Administrator roles.

The web project is in `src/CampusEvents`, and the xUnit project is in `tests/CampusEvents.Tests`. See [RTM.MD](RTM.MD) for verification evidence.

## Operations

- [Production readiness](docs/Production-Readiness.md)
- [Deployment operating procedure](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)

## Release and continuous integration

`CEMS CI` runs on pull requests to `main` and can be started manually or invoked by a deployment workflow. It restores and builds the solution in Release, runs the isolated SQL Server LocalDB suite, and uploads the test results. Successful runs package the published web app as a ZIP and record the source commit and SHA-256 digest in the run summary.

To reproduce the release checks locally from the solution root:

```powershell
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release --no-build -o .\artifacts\CampusEvents-Release
```

Provide hosted configuration separately from the Release ZIP. Follow the deployment procedure to apply reviewed migrations with a separate SQL identity before promotion. See the [final acceptance record](docs/Project1-Traceability.md) for deployment status.
