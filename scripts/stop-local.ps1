[CmdletBinding()]

Write-Host "Stopping Project_TSC local processes..."

$processes = Get-CimInstance Win32_Process |
    Where-Object {
        $_.CommandLine -match "AgriTrade.Api.csproj|next dev|node.*next"
    }

foreach ($process in $processes) {
    try {
        Stop-Process -Id $process.ProcessId -Force -ErrorAction Stop
        Write-Host "Stopped PID $($process.ProcessId)" -ForegroundColor Green
    } catch {
        Write-Warning "Could not stop PID $($process.ProcessId): $($_.Exception.Message)"
    }
}

Write-Host "No PostgreSQL service was stopped." -ForegroundColor Yellow
