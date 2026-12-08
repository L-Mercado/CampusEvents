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
