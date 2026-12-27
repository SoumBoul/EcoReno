$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

Write-Host "Restauration des outils..."
dotnet tool restore
if ($LASTEXITCODE -ne 0) { throw "Erreur outils" }

Write-Host "Restauration des dependances..."
dotnet restore EcoReno.slnx
if ($LASTEXITCODE -ne 0) { throw "Erreur dependances" }

Write-Host "Initialisation de la base de donnees..."
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"

dotnet tool run dotnet-ef database update --project EcoReno.csproj
if ($LASTEXITCODE -ne 0) { throw "Erreur base de donnees" }

Write-Host "Initialisation terminee."