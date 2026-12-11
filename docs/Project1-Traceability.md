# Project 1 traceability and acceptance evidence

The root [RTM.MD](../RTM.MD) contains dated requirement and test evidence for Lessons 1–8. This working record tracks final acceptance and links to [production-readiness checks](Production-Readiness.md).

## Status legend

| Status | Meaning |
| --- | --- |
| Planned | Work is scheduled. |
| Deferred | There is an approved deferral. |
| Partial | Some required behavior or evidence is available. |
| Implemented, unverified | The behavior exists and its verification is pending. |
| Verified for lesson slice | The specific behavior was observed in the recorded environment. |
| Failed | An executed check did not meet its expected result. |

## Acceptance records

| Requirement | Implementation | Evidence | Status |
| --- | --- | --- | --- |
| AC-010 | `tests/CampusEvents.Tests` and `.github/workflows/cems-ci.yml` | Lesson 8 baseline `3b5b19e` passed 89 tests. December 8, 2026 Lesson 9 Release build passed all 93 tests locally using migrated LocalDB databases. On December 9, [CEMS CI run 1](https://github.com/L-Mercado/CampusEvents/actions/runs/48426921242) passed on `main` at `455c7f1`, including the Release build, LocalDB suite, test-results upload, and release artifact upload. On December 11, [CEMS Azure Deploy run 48735935803](https://github.com/L-Mercado/CampusEvents/actions/runs/48735935803) passed the CI gate at `f337150` before deploying that run's Release ZIP. | Verified locally and on hosted CI for the deployed revision. |
| AC-012 | Release artifact and approved deployment | The [manual deployment record](Operations-SOP.md#lesson-10-manual-azure-deployment) retains the original release and hosted workflow evidence. The [GitHub Actions deployment record](Operations-SOP.md#lesson-10-github-actions-deployment) records the verified ZIP promotion to Windows App Service and HTTP 200 from the live Events catalog at `f337150`. Hosted multi-page navigation and isolated Azure SQL restore still need evidence. | Partial. |
| NFR-SEC-001 / NFR-SEC-003 / NFR-SEC-004 / FR-REG-009–010 | Controller authorization, ownership predicates, POST forms, and local User Secrets | December 8, 2026. Reviewed all mutation forms and actions for POST and antiforgery. Nine focused LocalDB HTTP cases passed. Organizer management linked to owned Draft, Published, and Cancelled registration lists. Administrator-only access was denied, and a dual-role user followed a cross-owner link. Neither current classroom password appeared in repository text files or Git patch history. | Verified for the local Lesson 9 review. |
| NFR-SEC-005 | Non-Development exception handler and shared Error page | December 7, 2026, local Windows host in Production mode with a deliberately unreachable local SQL endpoint. `GET /Events` returned HTTP 500, generic text, a reference ID, an Events link, and `Cache-Control: no-store`. The inspected response contained no SQL exception, connection details, or stack trace. | Verified for the local Lesson 9 fault scenario. |
| BR-EVT-002 / BR-EVT-006 / BR-REG-006 / NFR-REL-001–003 | Shared Event write lock and guarded lifecycle and Registration writes | December 8, 2026. LocalDB reported a blocked HTTP request behind the held Event lock in each of four cases: Publish, Organizer Cancel, Administrator Cancel, and Participant Cancel. After the holder committed an exact-start update, each request refused the mutation and preserved the Event status or Registration. The ownership cancellation regression also passed. | Verified for the start-time update committing first. Reverse lock order has not been directly observed in this check. |
