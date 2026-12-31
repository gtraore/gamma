param(
	[string]$projectName = (Read-Host "Saisir le nom du projet ")
)
$currentLocation = $PSScriptRoot
$rootProjectsPath = "$currentLocation\..\..\..\$projectName\$projectName.Service.Clients\Generator"
$scriptPath = "$rootProjectsPath\GenerateNswag.ps1"

if (-not (Test-Path $scriptPath)) {
    Write-Host ("Le fichier de script n'existe pas: " + $scriptPath) -ForegroundColor Red
    Exit
}

Set-Location $rootProjectsPath

& $scriptPath