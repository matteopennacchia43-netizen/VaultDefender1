$ErrorActionPreference = "Stop"

$releaseDir = ".\release\VaultDefender"
Remove-Item $releaseDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Path $releaseDir | Out-Null

dotnet publish .\src\VaultDefender.App\VaultDefender.App.csproj -c Release -r win-x64 --self-contained false -o "$releaseDir\App"
dotnet publish .\src\VaultDefender.Service\VaultDefender.Service.csproj -c Release -r win-x64 --self-contained false -o "$releaseDir\Service"

Copy-Item .\config "$releaseDir\config" -Recurse
Copy-Item .\docs "$releaseDir\docs" -Recurse
Copy-Item .\scripts "$releaseDir\scripts" -Recurse

Compress-Archive -Path $releaseDir -DestinationPath .\release\VaultDefender.zip -Force
Write-Host "Release created at .\release\VaultDefender.zip"
