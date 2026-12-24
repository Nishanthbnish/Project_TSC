# Fictional development data

`seed-demo` creates a demo buyer and supplier, one product with two variants, a warehouse, a released lot, one in-stock and one made-to-order listing, and demonstration verification records.

It refuses to run unless **all** of these hold: the environment is `Development`, the database host is local, and `Marketplace:AllowDemonstrationEligibility` is `true`. The API also refuses to start outside Development with that flag set.

## Enable

The password is yours to choose (12+ characters with upper, lower, digit and symbol). It is never stored in the repository.

```powershell
dotnet user-secrets set "DemoData:Password" "<your-local-password>" --project src\backend\AgriTrade.Api
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Marketplace__AllowDemonstrationEligibility = "true"
```

## Seed and run

```powershell
dotnet run --project src\backend\AgriTrade.Api --no-launch-profile -- seed-demo
dotnet run --project src\backend\AgriTrade.Api --no-launch-profile --urls http://localhost:5099
```

Sign in as `demo.supplier@example.test` or `demo.buyer@example.test`. Running `seed-demo` again changes nothing. Demo organizations and their listings are labelled "Demonstration" in the UI.

## Remove

```powershell
dotnet run --project src\backend\AgriTrade.Api --no-launch-profile -- remove-demo
Remove-Item Env:Marketplace__AllowDemonstrationEligibility
```

Removal deletes only the fixed demo identifiers, in one transaction. Audit events are retained. If you have created your own records that depend on demo rows, removal fails without changing anything.
