# Secure Document Storage Design

## Storage abstraction

`IDocumentStorage` separates document metadata and binary storage. Implementations:

- `LocalDocumentStorage`: local development outside public web directories under `.local-document-storage`.
- Future Azure Blob implementation: production object storage with private containers and short-lived links.

## Database metadata

PostgreSQL stores:

- Organization ownership.
- Associated entity.
- Category.
- Original display filename.
- Server-generated storage key.
- MIME type.
- File size.
- SHA-256 hash.
- Version.
- Authority and registration metadata.
- Issue and expiry dates.
- Scan and verification state.
- Upload and review actors.

## Upload security

- Maximum 10 MB.
- Allowed PDF, JPEG and PNG signatures and MIME types.
- Server-generated storage key.
- SHA-256 hash.
- Path traversal prevention.
- Organization-scoped authorization.
- Development malware adapter only.

## Malware limitation

The `DevelopmentMalwareScanner` is explicitly development-only and marks files `DevelopmentPassed`. It is not a production malware scanner and must not be enabled outside Development.

## Retrieval security

Document download requires organization membership or approved verification administrator/auditor role. The API streams private storage content; it does not expose server paths or public URLs.

## Versioning

A replacement document creates a new document version record, increments the document version and preserves the previous storage key and metadata.

## Recovery gaps

If storage succeeds and database persistence fails, the upload controller deletes the newly stored file. If database succeeds and scanning is unavailable, scan status remains Pending and the file is not production-approved.
