$ErrorActionPreference = "Stop"

$serviceName = "VaultDefenderService"
$exePath = "$PSScriptRoot\..\src\VaultDefender.Service\bin\Release\net8.0\VaultDefender.Service.exe"

Write-Host "Install service after publishing release build."
Write-Host "Example: sc.exe create $serviceName binPath= `"$exePath`" start= auto"
