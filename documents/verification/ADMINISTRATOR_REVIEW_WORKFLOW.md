# Verification Administrator Review Workflow

## Authorization

The review queue requires authentication, MFA and either:

- PlatformSuperAdministrator
- VerificationAdministrator

ReadOnlyAuditor may list or inspect permitted review information but must not approve or reject evidence or applications.

## Workflow

1. Organization creates Draft application.
2. Organization uploads evidence for applicable requirements.
3. Organization submits application.
4. Administrator lists applications with status and reviewer filters.
5. Administrator opens application and evidence.
6. Administrator reviews individual evidence:
   - Approved
   - Rejected
7. Administrator records overall decision:
   - Approved
   - Rejected
   - AdditionalInformationRequired
   - Suspended
8. The application and audit state history record the previous and new states.

## Blocking approval

Overall approval is rejected if any blocking application requirement is not Approved.

## Audit

State changes, evidence decisions and application decisions retain actor, timestamp, reason and correlation identifier where applicable.
