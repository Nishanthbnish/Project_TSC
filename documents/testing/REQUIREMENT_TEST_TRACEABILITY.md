# Identity and Organization Requirement-to-Test Traceability

| Requirement | Implementation | Executed evidence | Status |
|---|---|---|---|
| Secure user registration | ASP.NET Core Identity + cookie session | Backend runtime smoke | Implemented, partially tested |
| Duplicate email prevention | Identity unique normalized email | Database and existing model test | Implemented, partially tested |
| Verified login enforcement | `SignIn.RequireConfirmedEmail = true` | Runtime unverified login HTTP 403 | Implemented and tested |
| Email verification | Identity token generation and local adapter | Browser verification page plus local link test | Implemented, partially tested |
| Password reset | Identity reset token and generic response | Runtime reset request smoke | Implemented, partially tested |
| MFA setup and TOTP verification | Identity authenticator APIs | Unit/build validation | Implemented, not browser-tested |
| MFA login challenge | `TwoFactorAuthenticatorSignInAsync` | Code review/build | Implemented, not runtime-tested |
| Platform roles | Identity role definitions and local provisioning endpoint | Build and source review | Implemented, not tested |
| Public platform role prevention | Provisioning endpoint is development-only | Source review | Implemented, not runtime-tested |
| Organization creation | Transactional organization and owner membership | Runtime smoke | Implemented and tested |
| Organization isolation | Membership lookup in resource endpoints | Public 401 and cross-tenant 404 smoke | Implemented and tested |
| Invitation hash and expiry | SHA-256 token hash with expiry | Build/runtime source review | Implemented, not browser-tested |
| Invitation acceptance | Transactional membership creation | Source review/build | Implemented, not runtime-tested |
| Member suspension/removal | Status change and security stamp reset | Build/source review | Implemented, not runtime-tested |
| Final owner safeguard | Active-owner count before removal/suspension | Source review/build | Implemented, not runtime-tested |
| Frontend protected dashboard | Session API redirect | Playwright 2-test smoke | Implemented and tested |
| Public homepage and login | Next.js routes | Playwright smoke | Implemented and tested |
| Database migration | EF Core migrations | Migration list/update and runtime database health | Implemented and tested |
| Data Protection local persistence | Local file key directory | API startup key warning reviewed | Implemented, production storage blocked |
