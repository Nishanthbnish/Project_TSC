# Milestone 4.1 Security Validation

Validated source-level controls:
- Privileged verification decisions require review-admin role and session MFA.
- Read-only auditor access is isolated from review/decision operations.
- MFA setup rejects already-enrolled accounts.
- MFA session claims are both required for privileged operations.
- Document downloads and evidence review reject pending, failed, quarantined or rejected records.
- Identity-sensitive endpoints use partitioned rate limits.
- Membership suspension/removal updates the Identity security stamp.
- Eligibility is read-only and capability-centered.
- Upload and application decision state guards added for unsupported transitions.
- Document download authorization now combines tenant membership and exact latest-version quarantine status.
- Evidence review validates exact `DocumentVersionId` and exact-version scan/verification status.
- Production Data Protection startup requires an explicitly configured external key directory.

Automated tests executed: 10 passing unit tests.
