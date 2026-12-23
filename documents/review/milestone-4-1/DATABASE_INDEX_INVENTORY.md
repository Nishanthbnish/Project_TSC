# Milestone 4.1 Database Index Inventory

Relevant verification/document indexes:
- `IX_verification_evidence_ApplicationId_DocumentVersionId_Status`
- `IX_document_scan_results_DocumentId_DocumentVersionId_ScannedAtUtc`
- Verification application organization/status/date/id composite index.
- Verification application assigned reviewer/status/submitted-at index.
- Document organization/category/expiry index.
- Document organization/uploaded-at/id index.
- Unique document version `(DocumentId, VersionNumber)` index.
