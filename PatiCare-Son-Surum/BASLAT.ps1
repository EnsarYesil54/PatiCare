$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
if (-not $env:SeedAdmin__Password) { $env:SeedAdmin__Password = "sau" }
if (-not $env:PATICARE_URL) { $env:PATICARE_URL = "http://localhost:5082" }
dotnet run --no-launch-profile --urls $env:PATICARE_URL
exit $LASTEXITCODE
