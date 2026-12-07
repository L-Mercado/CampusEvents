# Campus Events Management System (CEMS)

COMP2052 Project 1 is a server-rendered ASP.NET Core MVC application. The Lesson 1 application provides Home, Privacy, and a temporary Events preview through a shared Razor layout and stylesheet.

## Prerequisites

- .NET 10 SDK
- Git
- VS Code with C# Dev Kit for the lesson walkthrough

## Run locally

Open the folder containing `CampusEvents.slnx` in VS Code. Run these commands in its terminal:

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```

Open the URL printed by the app. Select **Events** to see **Student Research Showcase** and **Student Center**. Press **Ctrl+C** in the terminal to stop the app.

The web project is in `src/CampusEvents`, and the xUnit project is in `tests/CampusEvents.Tests`. See [RTM.MD](RTM.MD) for verification evidence.
