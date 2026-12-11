# Production readiness

| Control | Owner | Environment and artifact | Check or observation | Status | Next action |
| --- | --- | --- | --- | --- | --- |
| Account request limits and lockout | Application maintainer | Login and Register POST policies in `Program.cs` | Localhost verification allowed five requests per action and rejected the sixth with HTTP 429. Login returned `Retry-After: 60`. The rejected Register created zero user rows. Sign-in recovered after the window reset, and logout ended the session. | Verified locally. Host policy pending. | Review the classroom budget of five requests per action and observed remote IP before deployment. Identity retains its existing failed-password behavior without account lockout. |
| HTTP logging | Application maintainer and host operator | `Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware` at Information in a temporary local Production-mode instance | December 8, 2026. Temporary console capture confirmed method, path, status, and duration for HTTP 200, 429, and 500. Query and password markers, the antiforgery token, cookie and body fields, and the database name were absent from the HTTP entries. The capture was removed after verification. | Verified locally. Hosted logging pending. | Host operator to approve the destination, access, and retention before enabling this category on the deployed host. |
| SQL privileges | Deployment operator and DBA | Azure SQL `CampusEventsDb` | The operator confirmed `cems_runtime` belongs to `db_datareader` and `db_datawriter`. It has no `db_owner` membership, `CREATE TABLE` permission, or `ALTER` permission on the `dbo` schema. Migrations used a separate SQL administrator connection. | Verified for the permissions checked. | Repeat the read-only permission check if the runtime identity or grants change. |
| Recovery | DBA and backup operator | Disposable LocalDB source and separate restore | December 8, 2026 restore verified fictional Events, Category and Organizer relationships, Registration, Identity membership, and migration history. See [rehearsal evidence](Recovery-and-Incident-Response.md#rehearsal-evidence). | Verified locally. Hosted recovery pending. | Approve the hosted restore target, recovery point objective, and recovery time objective. |

## Configuration and asset inventory

The current solution targets `net10.0` and uses the EF Core SQL Server and Identity EF integration packages at `10.0.13`. Lesson 10 identifies Azure App Service and Azure SQL as the deployment path. Hosted resources and operational settings still require verification.

| Setting or asset | Development source | Production owner and intended source | Deployment check |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Web project User Secrets and Windows LocalDB | Host operator and DBA configure the runtime connection in protected host settings | Confirm the deployed app reaches only its intended database over encrypted transport with certificate validation. |
| `SeedAccounts:*` | Local User Secrets | Application maintainer uses a separate, authorized approach to provision hosted privileged accounts | Confirm Production startup does not execute either Development initializer. Keep seed values out of the release and host configuration. |
| `ASPNETCORE_ENVIRONMENT` | Local launch profile | Host operator selects Production | Verify generic error handling and disabled Development seeding on the deployed host. |
| Application wall clock | `TimeProvider.System` and host local time. Tests use an explicit UTC−04 clock. | Application maintainer and host operator approve one campus time zone | Verify the effective zone and publish, registration, and cancellation boundaries on the host. Document daylight-saving behavior if applicable. |
| Identity application cookie | ASP.NET Core Identity and configured login and access-denied routes | Application maintainer and host operator | Verify HTTPS-only transport, `HttpOnly`, suitable `SameSite`, and the approved session expiry and renewal behavior. |
| Data Protection keys | Local developer profile | Host operator and key custodian approve protected persistent storage | Verify keys survive restart and a normal redeploy. Confirm the sharing policy across instances and isolation between unrelated environments. |
| Proxy, TLS, and network access | Local development host | Infrastructure operator configures the trusted proxy boundary, HTTPS, and SQL reachability | Verify the effective request scheme and client address, TLS and HSTS, and restricted SQL ingress. |

## Authority and privileges

| Authority | Responsibility | Boundary to verify |
| --- | --- | --- |
| Application runtime SQL principal | Run the data reads and writes needed by CEMS and Identity | Use the approved runtime database permissions. Verify routine CEMS requests succeed and runtime schema changes are denied. |
| SQL migration operator | Apply reviewed EF Core migrations during an authorized release | Use a separate credential while migrating. Confirm it is absent from the running app and routine request processing. |
| SQL Server administrator or DBA | Provision and revoke database access and authorize backups, restore, and exceptional maintenance | Keep instance or logical-server administration separate from CEMS login and role membership. |
| Identity and security authority | Approve privileged account provisioning and Organizer role governance | Verify role assignment and removal in fresh sessions. Decide whether the deployment requires a separate approval authority for administrators who can grant Organizer membership. |
| Data and privacy owner | Approve access to participant information and decisions about disclosure, retention, and incidents | Verify own-record and dual-role access rules. Approve who can read diagnostics and backups. |

The CEMS `Administrator` role governs web application operations. Organizer registration oversight requires Organizer membership and either event ownership or Administrator membership. The GitHub deployment identity has a separate Azure authorization boundary for publishing the application.

## Session keys, credentials, and network

- The host operator and key custodian must confirm where the key ring persists, which identity can read and write it, how keys are protected at rest, and how backup and rotation work. Keep key material out of Git and build artifacts. Verify an established sign-in survives a normal restart and redeploy using a test account.
- The DBA provisions and rotates SQL credentials and revokes compromised credentials. The host operator updates protected configuration and verifies connectivity after rotation. The application process and its runtime SQL principal each need only the access required for their own work.
- The infrastructure operator must confirm the approved forwarding sources before trusting forwarded scheme or client IP. Check HTTPS and HSTS at the public endpoint and confirm SQL access is restricted to approved clients.

Record the configured principals, the key store owner, and the observed restart, TLS, and least-privilege checks after deployment. These hosted checks are pending.

## Catalog, static assets, and release inputs

- **Query scope.** Public Index filters to Published future events and applies search and Category criteria before counting and retrieving the page. Administrator Event Oversight counts across owners and statuses. Both order by start time and ID, accept page sizes of 10, 25, and 50, and use database `Skip` and `Take`. Details reads counts by Event ID. My Registrations scopes by the signed-in user's ID. Organizer oversight authorizes the requested Event before projecting participant details. This source review establishes query shape and scope. Load measurements on the deployed database are pending.
- **Static assets, observed December 8, 2026.** The temporary Release publish ran locally in Production mode. The rendered stylesheet link included a content version. The endpoint returned HTTP 200 with `Cache-Control: no-cache`, `ETag`, and `Vary: Accept-Encoding`. Raw responses confirmed Brotli and gzip when requested, and an uncompressed response for identity encoding. The published public web root contained no JavaScript files. Hosted cache and compression behavior remain pending.
- **Package advisory audit, December 8, 2026.** SDK `10.0.404`, local EF CLI `10.0.13`, and `net10.0`. `dotnet package list --include-transitive --vulnerable` reported no vulnerable packages for either project from the configured sources, including NuGet.org. Audit context was the Lesson 9 working tree based on `3b5b19e`. The review found no tracked files matching ignore rules. The final release archive and SHA-256 digest will be recorded during the release handoff.

## Application time policy

**Blocked, campus policy undecided.** The supplied course material does not establish the institutional time zone or rules for ambiguous and skipped local times. Event scheduling still uses offset-free wall-clock values and the host's application clock. UTC−04 in the tests is a fixture convention. The application maintainer and campus policy owner must approve a zone identifier and DST rules before making the production clock independent of the host. Then verify startup configuration, the exact-start boundary with a differently configured host, and ambiguous and skipped local times. Security events use UTC independently of this decision.

## Data exposure and security events

| Data | Purpose and authorized audience | Exposure surfaces and policy owner |
| --- | --- | --- |
| Account display name and email | Sign-in, account display, authorized roster and account management | Account and roster pages, Identity tables, backups, and screenshots. Privacy owner to approve disclosure and evidence retention. |
| Membership and login state | Server authorization and Administrator role management | Identity tables, cookies, restricted diagnostic metadata, and backups. Identity authority to approve governance and incident access. |
| Event owner identifier | Server ownership and approved oversight | Event rows and administrative diagnostics. Application maintainer to limit identifier exposure. |
| Current Registration and timestamp | Seat counts, own registrations, and authorized rosters | Registration rows, protected pages, and backups. Privacy owner to decide post-event retention. |
| Privileged action and diagnostic records | Incident investigation and role governance | Restricted logs and approved exports. Host operator and security authority to approve access, retention, and tamper protections. |
| Backups and student evidence | Recovery and verification | Restricted storage or approved submission channel. Backup operator and privacy owner to approve encryption, access, and disposal. |

Security events record UTC time, action, actor ID, target type and ID, outcome, and request trace ID. Organizer grants and removals, Administrator cancellation, and allowed cross-owner or unavailable roster requests emit this metadata. Operational identifiers remain access-controlled. Hosted retention, export, and incident access are pending.

December 8, 2026 LocalDB verification: three focused HTTP tests passed. The captured roster and role-change logs contained the expected operation, identifiers, outcome, and trace. They omitted the tested display name, email addresses, and Event title. The Development host reported `SA Western Standard Time` with daylight saving disabled. This records the current host setting for troubleshooting.
