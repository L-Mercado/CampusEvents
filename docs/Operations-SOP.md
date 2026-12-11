# Deployment operating procedure

| Stage | Operator action and evidence |
| --- | --- |
| Approve | The deployment owner records the target, change window, reviewer, source commit, artifact SHA-256, and migration plan. |
| Preflight | Confirm the database and environment through read-only checks. Compare applied migrations with the release. Confirm protected host configuration, the separate runtime and migration identities, and the DBA's recovery point. |
| Change | Apply reviewed migrations with the migration identity, then promote the approved Release artifact. Record the actor, target, time, migration ID, and deployment result. |
| Verify | Check startup, public catalog, protected access, registration and cancellation, Organizer ownership, and Administrator workflows using approved test records. Record the artifact, schema version, HTTP results, and any correlation references. |
| Respond | If a smoke check fails, halt promotion. The deployment owner and DBA decide whether the prior binary is compatible with the current schema. Redeploy it only after that check. If data or schema recovery is needed, follow the [recovery runbook](Recovery-and-Incident-Response.md). Record the outcome and escalate unresolved failures. |

Keep release evidence and diagnostic references in the change record. Keep credentials and participant records in their approved storage.

## Lesson 9 local Release candidate

- December 8, 2026, Windows, .NET SDK `10.0.404`, Release build with zero warnings and errors, and 93 isolated LocalDB tests passed.
- Source was the Lesson 9 working tree based on commit `3b5b19e`. Rebuild from the committed revision in GitHub Actions for the deployment handoff.
- Local archive `artifacts/lesson-09-eb6e576a/cems-release.zip`. SHA-256 `E9A9EE0CEC2037FA8095FF6C78C955A357FC091DBB9D1867E15F3FF379C29795`.
- Local test evidence `test-results/Lesson09-Release.trx`. The ZIP and TRX stay in ignored output directories. Hosted CI execution, deployment approval, and promotion are pending.

## Lesson 10 manual Azure deployment

- Source commit `7759e91`. Local Release ZIP `artifacts/cems-release.zip`, SHA-256 `9FDD574602A7875DA70D2C27A9DD9DB8EFAB0EAD853269A0C7C912C80DB6D6A8`. The package was deployed manually to the Windows App Service `cems-web-l-mercado-win` in Brazil South.
- The operator confirmed hosted account creation, Administrator sign-in, and public visibility of the first published event. The hosted app uses Azure SQL database `CampusEventsDb` with the separate `cems_runtime` account.
- The operator reported completing the hosted cancellation and restart checks on December 11, 2026. Participant cancellation removes the registration and releases its seat. The restart check covered continued visibility of the published event and continued absence of the cancelled registration. See the [live Events catalog](https://cems-web-l-mercado-win-hbeubbcfb5ekeeg9.brazilsouth-01.azurewebsites.net/Events).
- The operator verified three roster access cases for a hosted test event. A different Organizer saw `Event not found`, the Administrator-only account was denied, and the same Administrator account could open the roster after receiving Organizer access and signing in again.
- The operator confirmed that Administrator cancellation changed a disposable published event to `Cancelled`, preserved its original Organizer, and removed it from the public catalog.
- For a hosted event with capacity one, the operator confirmed the second participant saw `No places are currently available`, had no entry in My Registrations, and the Organizer roster still contained one registration.
- After a normal restart of the Windows Web App, the operator confirmed the active registration was still listed, remaining capacity was zero, and the Organizer roster contained one entry. Both existing sessions remained signed in during this restart.
- The operator confirmed that Deployment Center reported success for the latest ZIP deployment to `cems-web-l-mercado-win`. The public Events catalog loaded without new errors in Log stream during the check.
- In a signed-out hosted catalog check, the operator verified HTTPS, event details, title search, category filtering, and the 10, 25, and 50 page-size selections. The dataset fit on one page, so Next and Previous navigation remain unverified on the host.
- The operator verified keyboard navigation and mobile layout on the hosted Events pages.
- Hosted recovery and the remaining hosted acceptance checks still need evidence.

## Lesson 10 GitHub Actions deployment

- On December 11, 2026, [CEMS Azure Deploy run 48735935803](https://github.com/L-Mercado/CampusEvents/actions/runs/48735935803) succeeded on `main` at `f337150bf7583f1514301bca472870fa5bda3842`. CI built the Release configuration, passed the SQL Server LocalDB and HTTP tests, uploaded test results, and published the Release ZIP and SHA-256 checksum.
- After CI passed, the deployment job downloaded that run's ZIP, verified its SHA-256 checksum, and deployed it to the Windows App Service `cems-web-l-mercado-win`. GitHub authenticated with OpenID Connect. The Azure managed identity `cems-github-deploy` trusts `L-Mercado/CampusEvents` on `main` and has Website Contributor scoped to that Web App.
- The pipeline verified the [live HTTPS Events catalog](https://cems-web-l-mercado-win-hbeubbcfb5ekeeg9.brazilsouth-01.azurewebsites.net/Events) after deployment. A separate request returned HTTP 200 and contained the catalog's search label. The manual deployment record above contains the authenticated workflow evidence. Hosted multi-page navigation and the isolated Azure SQL restore remain unverified.
