# Risk Register

| ID | Risk | Impact | Likelihood | Mitigation | Owner |
|---|---|---|---|---|---|
| R1 | Identity provider selection delays foundation | High | Medium | Define OIDC contract and local adapter; decide before implementation | Architecture |
| R2 | Regulatory data unavailable or incomplete | High | Medium | Manual reviewed workflow; no automated government claims | Compliance |
| R3 | Cross-tenant document leakage | Critical | Low/Medium | Resource-level authorization, signed links and adversarial tests | Security |
| R4 | Inventory over-allocation | High | Medium | Atomic reservation, row versioning and concurrency tests | Product/DB |
| R5 | Accepted quote changed | High | Low/Medium | Immutable accepted version and append-only revisions | Trading |
| R6 | False compliance-ready status | Critical | Medium | Published rules only, exact version storage and mandatory blocking checks | Compliance |
| R7 | Sensitive data overcollection | High | Medium | Data minimization and purpose-by-role forms | Privacy |
| R8 | External integration outage | Medium | High | Timeouts, retries, circuit breakers, outbox and manual recovery | Engineering |
| R9 | AI hallucination or prompt injection | High | Medium | RAG grounding, source citations, no consequential autonomy | AI/Security |
| R10 | Scope expansion/overengineering | High | Medium | Phase gates and MVP boundaries | Product |
| R11 | Payment mishandling | Critical | Low/Medium | Tracking only, provider confirmation, idempotency and reconciliation | Finance/Security |
| R12 | Missing recovery evidence | High | Medium | Automated backup and scheduled restoration drills | Operations |

## Escalation
Critical risks require owner review before implementation. Risks related to regulatory, financial or security behavior require explicit approval and specialist review.
