# Frontend End-to-End Tests

Playwright tests cover public homepage, login security screens and protected dashboard redirect behavior.

Run with:

```powershell
cd src/frontend
npx playwright install chromium
npm run test:e2e
```

The tests require the frontend and API to be running locally. They use fictional accounts only and do not bypass backend authentication.
