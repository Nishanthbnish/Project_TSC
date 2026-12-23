[CmdletBinding()]
param(
    [string]$FrontendUrl = "http://localhost:3000",
    [string]$ApiUrl = "http://localhost:5099",
    [int]$TimeoutSeconds = 10
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Continue"

function Test-HttpUrl([string]$Url) {
    try {
        $response = Invoke-WebRequest -Uri $Url -TimeoutSec $TimeoutSeconds -UseBasicParsing
        Write-Host "PASS $Url HTTP $($response.StatusCode)" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "FAIL $Url $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

$frontend = Test-HttpUrl $FrontendUrl
$live = Test-HttpUrl "$ApiUrl/health/live"
$ready = Test-HttpUrl "$ApiUrl/health/ready"
$openApi = Test-HttpUrl "$ApiUrl/openapi/v1.json"
$weather = Test-HttpUrl "$ApiUrl/WeatherForecast"

if ($frontend -and $live -and $ready -and $openApi) { exit 0 }
exit 1
