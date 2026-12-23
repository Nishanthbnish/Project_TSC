[CmdletBinding()]
param(
    [switch]$SkipDatabase
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "Project_TSC local setup" -ForegroundColor Cyan

if (-not (Test-Path "$root\.gitignore")) {
    throw "Run this script from the Project_TSC repository scripts folder."
}

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
$node = Get-Command node -ErrorAction SilentlyContinue
$npm = Get-Command npm -ErrorAction SilentlyContinue
$nativePsql = 'C:\Program Files\PostgreSQL\18\bin\psql.exe'
$pgIsReady = 'C:\Program Files\PostgreSQL\18\bin\pg_isready.exe'

if (-not $dotnet) { Write-Host "Missing: .NET SDK 10" -ForegroundColor Red } else { dotnet --version }
if (-not $node) { Write-Host "Missing: Node.js" -ForegroundColor Red } else { node --version }
if (-not $npm) { Write-Host "Missing: npm" -ForegroundColor Red } else { npm --version }

if (-not $dotnet -or -not $node -or -not $npm) {
    throw "Required application toolchains are missing."
}

npm --prefix "$root\src\frontend" install
& dotnet restore "$root\src\backend\AgriTrade.slnx"
& dotnet build "$root\src\backend\AgriTrade.slnx" --no-restore

if (-not $SkipDatabase) {
    if (-not (Test-Path $nativePsql) -or -not (Test-Path $pgIsReady)) {
        throw "PostgreSQL 18 native tools were not found. Install PostgreSQL or update the native tool path."
    }

    & $pgIsReady -h localhost -p 5432
}

Write-Host "Setup prerequisite and build checks completed." -ForegroundColor Green
