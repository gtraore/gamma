$SystemName = "Gamma"

$controllers = @()
$controllers += @{ ApiName = ‘Identity’; CopyToSender = "Identity"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Communication’; CopyToSender = "Communication"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Payment’; CopyToSender = "Payment"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Administration’; CopyToSender = "Administration"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Employee’; CopyToSender = "Employee"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Interaction’; CopyToSender = "Interaction"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }
$controllers += @{ ApiName = ‘Shopping’; CopyToSender = "Shopping"; NetCore20 = $true; ExtensionWebApiHost = ""; WebApiPort = "50100" }

# Check that the script file exists
$scriptPath =  $PSScriptRoot + "\..\..\..\Tools\Generator\GenerateNswag.ps1"
if (-not (Test-Path $scriptPath)) {
    Write-Host ("Le fichier de script n'existe pas: " + $scriptPath) -ForegroundColor Red
    Exit
}

# Execute the script
& $scriptPath -SystemName $SystemName -Controllers $controllers