# AgriTrade Nexus Workspace Instructions

- Project: AgriTrade Nexus (Project_TSC)
- Current phase: Phase 1 — Engineering Foundation
- Architecture: ASP.NET Core modular monolith and Next.js TypeScript frontend, with PostgreSQL.
- Preserve existing Phase 0 documentation and follow MASTER_SPECIFICATION.md and AGENTS.md.
- Work incrementally. Complete one approved milestone at a time.
- Do not implement marketplace or trade business features until the foundation is verified.
- Do not invent government, banking or regulatory integrations.
- Do not provision paid cloud resources or deploy to production without approval.
- Use least-privilege security, tenant isolation, auditability and RFC 9457 error responses.
- Every persisted feature requires validation, authorization, database constraints, tests and documentation.
- Never claim tests passed unless executed successfully.
- Update PROJECT_STATUS.md and CHANGELOG.md after every milestone.
