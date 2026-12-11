# Recovery and incident response

## Catalog outage or migration mismatch

1. The host operator reproduces the failing request with an approved test account when needed. Record time, HTTP status, correlation reference, and affected scope. Check startup and one other public page to distinguish an application-wide failure from a catalog failure.
2. Confirm the deployed artifact and environment. Check whether the app reaches the intended SQL database and whether its migration history matches the release. Use read-only access and restricted logs for diagnosis.
3. The deployment owner pauses further changes on an artifact or schema mismatch. The DBA investigates SQL availability, connectivity, permissions, and recovery options. A binary rollback requires schema compatibility.
4. If restore is approved, the DBA selects the recovery point and restores it to an isolated database first. Verify Events and their Category and Organizer relationships, current Registrations, Identity accounts and role mappings, and `__EFMigrationsHistory`. Compare the result with the selected recovery point before any production promotion.
5. The host operator verifies the restored app using approved test records. The incident owner records actual data loss, downtime, and the release or restore decision. Protect and dispose of the restored copy under the approved retention policy.

The institution's service owner and DBA must approve the recovery point objective and recovery time objective. Losing current Registrations can change available capacity and participant expectations.

## Unexpected privileged role change and roster access

1. The security owner correlates the Organizer grant and cross-owner roster access by UTC time, actor and target IDs, outcome, and trace ID. Compare them with authorized changes.
2. If the activity is unauthorized, the identity authority contains the account, removes improper access, and revokes affected sessions through approved procedures. Verify the result with a fresh session.
3. Preserve limited audit metadata under restricted access. The security owner establishes the scope of accounts, events, and rosters involved. The privacy owner decides notification, retention, and disclosure under institutional policy.
4. The security and host owners decide whether credentials or keys require revocation or rotation and assess the session impact. Restore approved access, verify ordinary and dual-role boundaries, and record the incident review.

## Rehearsal evidence

The local Production-mode fault scenario returned a generic HTTP 500 and a correlation reference when SQL was unreachable. The host operator can use that reference to locate restricted diagnostics, then verify database identity and migration state before deciding on remediation. This verifies diagnosis at the application boundary. A production recovery target and institution-approved RPO and RTO remain pending.

On December 8, 2026, a local operator applied the project's migrations to a disposable SQL Server Express LocalDB database, inserted fictional records, and took a copy-only backup with checksums. The operator restored it with checksums to a separate database and compared the Event, Category, capacity, Organizer, current Registration, Identity role membership, and migration history. The compared results matched. Both disposable databases and the backup were removed after verification. The initial fixture insert required `sqlcmd -I` to enable `QUOTED_IDENTIFIER` for Identity's filtered index.

The isolated Azure SQL restore rehearsal remains unexecuted. The local rehearsal verified the recovery procedure against SQL Server Express LocalDB. The hosted restart verified retained application data and sessions. An Azure SQL restore requires an approved isolated target and recovery point.
