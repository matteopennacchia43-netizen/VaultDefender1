param(
    [string]$VaultPath = "C:\Vault"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $VaultPath)) {
    New-Item -ItemType Directory -Path $VaultPath | Out-Null
}

Write-Host "Applying defensive ACL example to $VaultPath"
Write-Host "This example removes inherited permissions and grants Administrators full control."

icacls $VaultPath /inheritance:r
icacls $VaultPath /grant Administrators:F
icacls $VaultPath /grant SYSTEM:F

Write-Host "Done. Review permissions before storing important data."
