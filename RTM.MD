# Requirements Traceability Matrix

Requirements are from the Campus Events Management System SRS v1.4.0. Evidence below is from local Windows development on December 6, 2026.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| §§3.1–3.2 | `CampusEvents.slnx`, ASP.NET Core MVC and Razor in `src/CampusEvents`, project CSS, xUnit in `tests/CampusEvents.Tests` | `dotnet test --no-restore -m:1` built both projects and passed `Index_ReturnsViewWithExpectedTemporaryTitle` (1 passed, 0 failed). | Partial. Persistence, authentication, and deployment follow in later lessons. |
| §9.2 | `GET /Events` through `EventsController.Index()` and `Views/Events/Index.cshtml` | The static preview returned HTTP 200. The current action passed the automated title check, and the student confirmed that the browser rendered Student Research Showcase and Student Center. | Verified for the Lesson 1 Events preview. |
