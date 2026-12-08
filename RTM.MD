# Requirements Traceability Matrix

Requirements are from the Campus Events Management System SRS v1.4.0. Evidence below is from local Windows development on December 6, 2026.

## Lesson 1

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| §§3.1–3.2 | `CampusEvents.slnx`, ASP.NET Core MVC and Razor in `src/CampusEvents`, project CSS, xUnit in `tests/CampusEvents.Tests` | `dotnet test --no-restore -m:1` built both projects and passed `Index_ReturnsViewWithExpectedTemporaryTitle` (1 passed, 0 failed). | Partial. Persistence, authentication, and deployment follow in later lessons. |
| §9.2 | `GET /Events` through `EventsController.Index()` and `Views/Events/Index.cshtml` | The static preview returned HTTP 200. The current action passed the automated title check, and the student confirmed that the browser rendered Student Research Showcase and Student Center. | Verified for the Lesson 1 Events preview. |

## Lesson 2

Verification used SQL Server Express LocalDB. The xUnit run passed all five cases, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-001 / AC-001 | Public Events catalog and Details views | Live request returned HTTP 200 and listed Library Research Night followed by Career Networking Lunch. The student confirmed Details navigation and the missing-event page. | Partial. Search, filters, pagination, and registration availability follow in later lessons. |
| FR-SRH-001–002 / BR-EVT-005 | Published and future-start query ordered by start and ID | SQL Server regression test verified eligible results, the start-time boundary, exclusions, and deterministic ordering. | Verified for Lesson 2. |
| FR-SRH-003 | `EventsController.Details` and `EventNotFound.cshtml` | Published Details returned HTTP 200. A missing event returned HTTP 404. SQL Server regression test verified that draft and missing IDs select the 404 view. | Verified for Lesson 2. |
| FR-SRH-004 | `Details.cshtml` | Published Details rendered the configured capacity. | Partial. Live availability follows in Lesson 7. |
| FR-SRH-008 / BR-CAT-001 | Published-only Details and initial Category mapping | Cancelled Details and case-insensitive Category uniqueness are scheduled for later lessons. | Deferred. |
| BR-EVT-001 / BR-EVT-003–004 / BR-CAT-002 | `InitialCemsCatalog` migration | SQL Server inspection confirmed enabled date-order and capacity checks, plus foreign keys to Category and Organizer with `NO_ACTION` on delete. | Verified in the applied schema. |
| AC-008 / AC-010 / AC-013 | Migration, `DbInitializer`, isolated SQL Server tests, and `README.md` | SQL Server recorded the migration and five Development events. Three tests ran the initializer twice against empty and partially populated databases and verified no duplicates or overwritten sample data. | Partial. Later lessons add critical workflow coverage. |

## Lesson 3

Verification used local Windows, migrated SQL Server Express LocalDB test databases, a fixed April 15, 2026 clock at UTC−04, and the ASP.NET Core HTTP test host.

December 7, 2026 local run. Build completed with zero warnings and zero errors. All 21 tests passed, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| FR-SRH-001–003 | `EventsController.Index` and `Details` | SQL Server controller regression checks cover public eligibility, chronological ordering with an ID tie-breaker, and draft and missing Details responses. | Verified for this slice. |
| FR-SRH-005–006 | Index predicates and GET form | Regression checks cover combined criteria. Live Development HTTP requests verified title and location searches and retained filters. | Verified for this slice. |
| FR-SRH-007 | Catalog empty state | Live HTTP check returned 200 with the no-results message and no range or page links. | Verified for this slice. |
| FR-SRH-009 / SRS §11 | Paginated Index and shared Bad Request view | SQL Server checks cover all allowed sizes and filtered page boundaries. HTTP tests cover malformed page normalization, HTML 400 responses, and first/last-page links with retained filters and correct ranges. | Verified for this slice. |
| UC-001 / AC-001 / AC-010 | Public catalog, Details, and automated verification | Search, category filtering, and pagination are exercised. | Partial. Live registration availability and cancelled Details remain open. |
| NFR-ACC-001–003 / NFR-COM-002 | Catalog Razor markup and responsive styles | HTTP tests exercised rendered navigation. Manual keyboard and narrow-viewport checks for the new form are pending. | Partial. |

## Lesson 4

December 7, 2026 local verification used the .NET 10 SDK, SQL Server Express LocalDB, and isolated databases for the xUnit HTTP suite. The solution built with zero warnings and zero errors. All 29 tests passed, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-002 / FR-ACC-001–002 | Registration form, `AccountController.Register`, and Identity user store | HTTP tests verified account creation and duplicate rejection with a single persisted user. | Verified for this slice. |
| FR-ACC-003–004 | Login form and `SignInManager` | HTTP tests verified valid credentials and generic feedback for unknown email and wrong password. Both local classroom accounts signed in and displayed their own identity. | Verified for this slice. |
| FR-ACC-005 / NFR-SEC-003 | Authenticated, antiforgery-protected Logout POST | HTTP tests verified token rejection and session termination. Both classroom accounts lost access to Participant Area after logout. | Verified for this slice. |
| FR-ACC-006 / BR-AUT-001 / BR-AUT-004 | Protected Participant Area and role authorization | Anonymous requests redirected to Login. A signed-in Participant reached the protected page. A test-only Organizer endpoint denied a regular account and accepted an Organizer. | Verified for this slice. |
| FR-ACC-007 | Local return URL handling | HTTP tests verified the local Login return path and fallback to Events when a submitted return URL was external. | Verified for this slice. |
| NFR-SEC-001–005 | Identity persistence, Development account configuration, and account responses | LocalDB verified initialized account metadata and both role assignments. Development credentials were stored in User Secrets. HTTP checks covered generic sign-in errors and antiforgery. | Partial. Later lessons add protected production workflows. |
| AC-002 / AC-010 | Account workflows and regression suite | Build, isolated tests, and local HTTP checks passed. Wider role-sensitive and registration-capacity workflows follow in later lessons. | Partial. |

The applied `AddIdentityAuthentication` migration preserved the `seed-organizer-001` key, all five Event IDs and their organizer references, and all three Categories. SQL Server reported both existing Event foreign keys and the new Identity user-name and email indexes.

## Lesson 5

December 7, 2026 local verification used the .NET 10 SDK and isolated migrated SQL Server Express LocalDB databases. `dotnet test -m:1` built both projects and passed all 40 tests, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-005 / FR-EVT-001–003 | `EventsController.Create`, `EventInputModel`, and `Create.cshtml` | Valid POST redirected to Manage and persisted a Draft with the authenticated Organizer and the server-selected creation time. | Partial. Lifecycle actions follow in Lesson 6. |
| FR-EVT-005 / BR-AUT-002 | `EventsController.Manage` and `Manage.cshtml` | Isolated HTTP checks verified the Organizer role and ownership boundary. The Development Administrator received HTTP 403 on the direct Manage URL. | Verified for this slice. |
| FR-EVT-004 / BR-EVT-001 / BR-EVT-003–004 | Event input model, Category lookup, and guarded writes | HTTP tests rejected required and whitespace-only inputs, invalid date order, nonpositive capacity, and an unknown Category. Rejected submissions preserved the database. | Verified for Draft Create/Edit. |
| FR-EVT-006 / BR-AUT-004 | Edit GET and POST with owner and Draft eligibility predicates | An owned Draft accepted valid changes and retained its owner, status, and creation time. Foreign, Published, and Cancelled requests returned 404 and left records unchanged. | Partial. Published edit and lifecycle behavior follow in Lesson 6. |
| NFR-SEC-003 / NFR-REL-001–002 | Antiforgery-protected forms, input allowlist, and guarded persistence | HTTP tests verified valid writes and unchanged persisted state after rejected edits and invalid input. | Partial. Reliability and security verification continue in later lessons. |
| NFR-USA-002 / NFR-ACC-001–003 / NFR-COM-002 | Organizer Razor views and stylesheet | HTTP tests verified retained form values, category choices, and validation feedback. Manual keyboard and narrow-viewport checks remain pending. | Partial. |
| FR-SRH-009 / FR-ACC-001–007 / AC-010 | Existing catalog and account tests plus new Organizer HTTP tests | All 40 cumulative cases passed. | Partial. Later lessons add registration capacity and additional authorization scenarios. |

## Lesson 6

December 7, 2026 local verification used .NET 10, the ASP.NET Core HTTP test host, and isolated migrated SQL Server Express LocalDB databases. The lifecycle tests used a fixed April 15, 2026 clock at UTC−04. The build completed with zero warnings and zero errors. All 60 tests passed, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-005 / FR-EVT-007 / BR-EVT-002 | Publish POST and Manage action controls | HTTP and SQL checks verified future Draft publication. Wrong-state, exact-start, past-start, and foreign requests preserved the row. | Verified for this slice. |
| FR-EVT-008 / BR-EVT-005 / FR-SRH-001–002 / FR-SRH-009 | Public Index eligibility, filtering, and pagination | A matching Event entered filtered results after Publish and left after Cancel. The inherited page-size and ordering tests passed. | Verified for this slice. |
| FR-EVT-009–010 / FR-SRH-008 / BR-EVT-006–007 | Cancel POST and public Details | Valid cancellation preserved the Event record. Invalid requests left it unchanged. Cancelled Details returned HTTP 200 with a notice, while public catalog excluded the Event. | Verified for this slice. |
| FR-EVT-011 / BR-EVT-008 | Delete confirmation GET and `DeleteConfirmed` POST | Confirmation and direct GET requests preserved the row. An owned Draft was removed on confirmed POST. Wrong-state and foreign Events were preserved. | Partial. The current-registration guard follows in Lesson 7. |
| FR-EVT-004 / FR-EVT-006 / BR-EVT-009–010 | Draft and Published Edit | Valid edit preserved owner, status, and creation time. Invalid input, foreign IDs, and Cancelled Events were refused without a write. The Development Organizer's four eligible Edit links opened the form. | Partial. The registration-aware capacity floor follows in Lesson 7. |
| FR-ACC-006 / BR-AUT-001–002 / BR-AUT-004 / NFR-SEC-001 / NFR-SEC-003 | Server-side role, ownership, and antiforgery checks | HTTP tests exercised anonymous and non-Organizer access, foreign IDs, and missing tokens. Rejected mutations preserved persisted state. | Verified for the Organizer lifecycle slice. |
| NFR-USA-003–004 / NFR-ACC-001–003 | Management feedback, confirmation, and action controls | HTTP checks verified the presence of the expected controls and feedback. Manual keyboard and narrow-viewport checks remain pending. | Partial. |
| AC-003 / AC-005 / AC-009–010 | Lifecycle and cumulative regression suite | Full LocalDB run passed all 60 cases. | Partial. Participant registration and concurrency coverage follow in Lesson 7. |

## Lesson 7

Verification used Windows, .NET 10, SQL Server Express LocalDB, and disposable databases migrated through `AddParticipantRegistrations`. Service and HTTP tests used a fixed April 15, 2026 application clock at UTC−04.

Local verification on December 7, 2026. `dotnet build -m:1` completed with zero warnings and zero errors. The full regression run passed all 73 tests, with zero failures and zero skips.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-003 / FR-REG-001–005 / BR-REG-001–004 | `RegistrationService`, protected Register POST, SQL Server transaction and unique User/Event index | HTTP checks verified successful registration, draft refusal, authentication, and antiforgery. SQL Server tests verified duplicate refusal and two independent attempts at the final seat yielding one success, one full response, and one persisted row. | Verified for this slice. |
| UC-004 / FR-REG-006–008 / BR-REG-005–006 | My Registrations and owner-scoped Cancel POST | HTTP checks verified that a user sees and can cancel their own registration, a foreign ID is refused, and the foreign row remains. The Cancel POST checks the scheduled start. Manual exact-start and cancelled-event cases remain pending. | Partial. |
| FR-SRH-004 / FR-SRH-008 | `EventDetailsViewModel` and Details view | Direct action test verified persisted count and availability. Development HTTP returned zero registrations and 60 remaining seats for Library Research Night, 200 for Cancelled Details, and 404 for Draft Details. | Verified for this slice. |
| FR-EVT-011 / BR-EVT-008 | Transactional Delete POST and registration existence check | Tests verified refusal for a Draft with a current Registration and successful deletion of an eligible Draft without Registrations. | Verified for this slice. |
| FR-EVT-004 / FR-EVT-006 / BR-EVT-009 | Transactional Edit POST and capacity floor | Tests verified refusal below the current count and consistent persisted capacity and registrations when Register and Edit requests ran in either order or concurrently. | Verified for this slice. |
| NFR-REL-001–003 / AC-005 / AC-009 | SQL Server constraints, coordinated writes, and refusal feedback | Applied schema inspection found both foreign keys and the unique User/Event index. The initial Registration table was empty, and existing event and user records were preserved. | Partial. The separate two-session SQL lock observation remains pending. |
| AC-004 / FR-ACC-006 | Register, My Registrations, and Cancel | Isolated authenticated HTTP checks verified the Participant workflows and protected endpoints. Manual keyboard and narrow-viewport checks remain pending. | Partial. |
| AC-010 | Cumulative test suite | All 73 cases passed, including isolated registration, final-seat concurrency, and authorization cases. | Verified for this slice. |

## Lesson 8

Verification used Windows, .NET 10, the ASP.NET Core HTTP test host, and isolated SQL Server Express LocalDB databases migrated through `EnforceCategoryNameUniqueness`. The Development migration preserved existing Category IDs and names and all Event-to-Category references.

December 7, 2026 local run. `dotnet build -m:1` completed with zero warnings and zero errors. All 89 regression tests passed, with zero failures and zero skips.

Development HTTP checks with the two classroom accounts returned 200 for the Administrator dashboard, Event Oversight, Organizer Membership, Category Management, and the owned Organizer registration list. The registration list displayed the current count and remaining capacity. Event Oversight showed a Cancelled Event and omitted participant-list links for the Administrator-only session.

| SRS reference | Implementation | Verification and evidence | Status |
| --- | --- | --- | --- |
| UC-006 / FR-REG-009–010 | Organizer registration projection and authorized Event lookup | HTTP verified access for an Organizer on their own event and for a dual-role account on a foreign event. A foreign Organizer received 404 without participant disclosure. Participant and Administrator-only accounts were denied. | Verified for this slice. |
| FR-ADM-001 / BR-AUT-003–004 | Administrator authorization on dashboard, events, users, and categories | Direct HTTP requests by a signed-in Participant were denied at all four Administrator entry points. | Verified for this slice. |
| FR-ADM-002 / UC-007 | Existing-account Organizer grant and removal | Fresh sessions reflected promotion and removal. The account identity, acting Administrator's membership, and existing Event ownership were preserved. | Verified for this slice. |
| FR-ADM-003 / UC-008 | Administrator Event query and paginated view | HTTP fixture verified a default 10-row page, above-range normalization to the last page, cross-owner and Cancelled Event visibility, invalid size 400, and the Administrator-only registration link restriction. | Verified for this slice. |
| FR-ADM-004 / FR-EVT-010 / UC-008 | Administrator cancellation POST | HTTP and SQL checks verified eligible cancellation, retained ownership and navigation state, and refusal for invalid states, exact/past start, and missing antiforgery token. | Verified for this slice. |
| FR-ADM-005–006 / BR-CAT-001 | Category forms and case-insensitive unique index | HTTP checks verified create, conflicting rename rejection, and unchanged-name edits. SQL Server rejected case-variant duplicates. Development schema showed the unique index and a case-insensitive 100-character column. | Verified for this slice. |
| FR-ADM-007 / BR-CAT-002 | Category deletion confirmation and restrictive Event relationship | HTTP and SQL checks verified that a referenced Category and its Event were preserved and that an unused Category could be deleted. | Verified for this slice. |
| AC-006 / AC-007 / AC-009–010 | Oversight and Administrator workflows | Automated HTTP and persistence checks exercised the role and ownership matrix. Manual keyboard and narrow-viewport checks remain pending. | Partial. |

## Lesson 9

The [final acceptance record](docs/Project1-Traceability.md) carries the Lesson 9 evidence forward. On December 8, 2026, the local Release build completed with zero warnings and zero errors, and all 93 LocalDB tests passed. The [production-readiness record](docs/Production-Readiness.md) includes the observed hardening controls and pending host decisions. The [deployment SOP](docs/Operations-SOP.md) records the local Release package and checksum. Hosted CI, CD, and live acceptance evidence remain pending.
