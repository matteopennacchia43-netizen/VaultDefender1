$ErrorActionPreference = "Stop"

Write-Host "Building VaultDefender.Shared..."
dotnet build .\src\VaultDefender.Shared\VaultDefender.Shared.csproj

Write-Host "Building VaultDefender.App..."
dotnet build .\src\VaultDefender.App\VaultDefender.App.csproj

Write-Host "Building VaultDefender.Service..."
dotnet build .\src\VaultDefender.Service\VaultDefender.Service.csproj

Write-Host "Build complete."
