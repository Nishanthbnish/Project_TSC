[CmdletBinding()]
param(
    [string]$ApiUrl = "http://localhost:5099",
    [ValidateSet("PlatformSuperAdministrator","VerificationAdministrator","ComplianceAdministrator","SupportAdministrator","ReadOnlyAuditor")]
    [string]$Role = "VerificationAdministrator"
)

$Email = Read-Host "Existing account email"
$ProvisionKey = Read-Host "Development provisioning key" -AsSecureString
$ProvisionKeyPtr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($ProvisionKey)
try {
    $KeyValue = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ProvisionKeyPtr)
} finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ProvisionKeyPtr)
}

try {
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $csrf = Invoke-RestMethod -Uri "$ApiUrl/api/v1/auth/csrf" -WebSession $session
    $body = @{ email = $Email.Trim(); role = $Role } | ConvertTo-Json
    Invoke-RestMethod -Uri "$ApiUrl/api/v1/admin/development/provision" `
        -Method Post `
        -WebSession $session `
        -Headers @{ "X-XSRF-TOKEN" = $csrf.requestToken; "X-AgriTrade-Admin-Provision-Key" = $KeyValue } `
        -ContentType "application/json" `
        -Body $body
} catch {
    Write-Error "Administrator provisioning failed: $($_.Exception.Message)"
    exit 1
} finally {
    $KeyValue = $null
}
