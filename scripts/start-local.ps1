[CmdletBinding()]
param(
    [switch]$BackendOnly,
    [switch]$FrontendOnly
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "The .NET 10 SDK is not available on PATH."
}
if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    throw "Node.js is not available on PATH."
}

if (-not $FrontendOnly) {
    Start-Process -FilePath "powershell.exe" -ArgumentList "-NoExit", "-Command", "Set-Location '$root'; dotnet run --project 'src/backend/AgriTrade.Api/AgriTrade.Api.csproj'" -WorkingDirectory $root
}

if (-not $BackendOnly) {
    Start-Process -FilePath "powershell.exe" -ArgumentList "-NoExit", "-Command", "Set-Location '$root/src/frontend'; npm run dev" -WorkingDirectory "$root\src\frontend"
}

Write-Host "Frontend: http://localhost:3000"
Write-Host "Backend: http://localhost:5099"
Write-Host "OpenAPI: http://localhost:5099/openapi/v1.json"
Write-Host "Use scripts/check-health.ps1 to verify the processes."
