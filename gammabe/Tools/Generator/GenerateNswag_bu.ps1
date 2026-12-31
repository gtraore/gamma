Param(
    [Parameter(Mandatory)] [string]$SystemName,
    [Parameter(Mandatory)] [Array]$Controllers,
    [string]$ExtensionWebApiHost
)

$startPath =  (Get-Location).tostring()

Write-Host ("Generation de NSwag pour $SystemName`n") -ForegroundColor Green

$TSServicesAddress = "..\Angular\"
$TSServicesAddress = "$startPath\" + $TSServicesAddress
$TSServicesAddress = (Resolve-Path -Path $TSServicesAddress).tostring()

##############
$extensions = @()
For ($i=0; $i -lt $controllers.Length; $i++) {
	$duplicate = $false
	For ($j = 0; $j -lt $extensions.Length; $j ++) {
		if ($extensions[$j].NetCore20 -eq $controllers[$i].NetCore20 -And $extensions[$j].ExtensionWebApiHost -eq $controllers[$i].ExtensionWebApiHost) {
			$duplicate = $true
		}
	}
	if ($duplicate -eq $false) {
		$extensions += @{ NetCore20 = $controllers[$i].NetCore20; ExtensionWebApiHost = $controllers[$i].ExtensionWebApiHost }
	}
}
###
For ($i=0; $i -lt $extensions.Length; $i++) {
	if ($extensions[$i].NetCore20 -eq $true) {
		$AdresseWebApi = $startPath + '\..\..\' + $SystemName + '.Service.WebApiHost' + $extensions[$i].ExtensionWebApiHost + '\'
		$AdresseWebApi = Resolve-Path -Path $AdresseWebApi
		Write-Host ("Publication de l'api .NetCore : " + $AdresseWebApi) -ForegroundColor Blue
	}
	else {
		$AdresseWebApi = $startPath + '\..\..\' + $SystemName + '.Service.WebApiHost' + $extensions[$i].$ExtensionWebApiHost + '\'
		$AdresseWebApi = Resolve-Path -Path $AdresseWebApi
		Write-Host ("Publication de l'api .Net Win x86 : " + $AdresseWebApi) -ForegroundColor Blue
	}
	$AdressePublish = "$($AdresseWebApi)bin\Release\PublishOutput"
	dotnet publish --output $AdressePublish --configuration "Release" $AdresseWebApi
	Write-Host ("Publication terminé`n`n")
}
##############

##############
if ($hasNotDotNetCore -eq $true) {
	$AdresseWebApi = $startPath + '\..\..\' + $SystemName + '.Service.WebApiHost' + $ExtensionWebApiHost + '\'
	Write-Host ("Publication de l'api .Net Win x86 : " + $AdresseWebApi)
	$AdressePublish = "$($AdresseWebApi)bin\Release\PublishOutput"
	dotnet publish --output $AdressePublish --configuration "Release" $AdresseWebApi
	Write-Host ("Publication terminé`n`n")
}
##############

Write-Host ("Suppression des vieux fichiers Swagger.json")
Remove-Item "$startPath\..\..\Swagger\*.json"
Write-Host ("Suppression terminé`n")

For ($i=0; $i -lt $controllers.Length; $i++) {
	$ControllerName = $controllers[$i].ApiName
	$ControllerNameUpper = $ControllerName.ToUpper()
	$ControllerNameLower = $ControllerName.ToLower()
	
	Write-Host ("`n #####" + $ControllerName + "##### `n`n") -ForegroundColor Blue

    # Generer le fichier nswag de configuration NSWAG
	$NswagFile = "$startPath\" + $ControllerName + "Client.nswag"
	if (Test-Path $NswagFile) {
		$NswagFile = Resolve-Path -Path $NswagFile
	}
	Write-Host ("Generation du fichier Nswag : " + $NswagFile)		
	
	if($controllers[$i].NetCore20 -eq $true) {
		$templateFile = "$PSScriptRoot\TemplateDotNetCore.nswag"
	}
	else {		
		$templateFile = "$PSScriptRoot\TemplateWin86.nswag"
	}
	$templateFile = Resolve-Path -Path $templateFile
		
	(Get-Content $templateFile).`
	replace('[SystemName]', $SystemName).`
	replace('[PascalCaseController]', $ControllerName).`
	Replace('[TSServicesAddress]', $TSServicesAddress.Replace("\","/")).`
	Replace('[LowerCaseController]', $ControllerNameLower).`
	Replace('[UpperCaseController]', $ControllerNameUpper).`
	Replace('[ExtensionWebApiHost]', $controllers[$i].ExtensionWebApiHost).`
	Replace('[WebApiPort]', $controllers[$i].WebApiPort) `
	| Set-Content $NswagFile
	Write-Host ("Generation du fichier Nswag terminé`n`n")
	
	# Effacer les vieux fichier TS
	$TSFile = $TSServicesAddress + $ControllerNameLower + '-http.service.ts'
	$TSFile = $TSFile.Replace("[LowerCaseController]", $ControllerNameLower)
	if (Test-Path $TSFile) {
		Write-Host ("Suppression du vieux fichier TS : " + $TSFile)
		Remove-Item $TSFile
	}

	# Executer Nswag
	Write-Host ("`n`nExécution du Nswag : " + $NswagFile)
	if ($controllers[$i].NetCore20 -eq $true) {
		$NswagDotNetCore = ${Env:ProgramFiles(x86)} + '\Rico Suter\NSwagStudio\Net90\dotnet-nswag.dll'
		dotnet $NswagDotNetCore run $NswagFile
	}
	else {
		nswag.x86 run $NswagFile /runtime:WinX86
	}
	Write-Host ("Exécution du Nswag terminé`n")

    # Fix iCollection
    $CSFile = $startPath + "\..\" + $ControllerNameLower + "\" + $ControllerNameLower + "Client.cs"
    $CSFileContent = [System.IO.File]::ReadAllText($CSFile)
    $CSFileContentAfter = $CSFileContent.Replace("new System.Collections.Generic.ICollection<","new List<")
    $CSFileContentAfter = $CSFileContentAfter.Replace("System.Collections.Generic.ICollection<","IList<")
    if (-Not $CSFileContent.equals($CSFileContentAfter)) {
		Write-Host ("correction de iCollection dans le fichier CS : " + $CSFile)
        $CSFileContentAfter = "using System.Collections.Generic;`r`n" + $CSFileContentAfter
	    [System.IO.File]::WriteAllText($CSFile, $CSFileContentAfter)
        Write-Host ("Correction de iCollection terminé`n`n")
    }
	
	# Changer namespace dans le fichier TS
	$TSFile = $TSServicesAddress + $ControllerNameLower + '-http.service.ts'
	$TSFile = $TSFile.Replace("[LowerCaseController]", $ControllerNameLower)
	Write-Host ("Changement de namespace & http import dans le fichier TS : " + $TSFile)
	$TSFileContent = [System.IO.File]::ReadAllText($TSFile).`
	Replace("namespace ", "export class " + $ControllerName + "ServiceAgent { }`nexport namespace ").`
	Replace("HttpClient, HttpHeaders, HttpParams, HttpResponse, HttpResponseBase, HttpErrorResponse","HttpClient, HttpHeaders, HttpResponse, HttpResponseBase")
	$TSFileContent = "/* spellcheck: off */`r`n" + "`r`n" + $TSFileContent
	[System.IO.File]::WriteAllText($TSFile, $TSFileContent)
	Write-Host ("Changement de namespace terminé`n")

    if (-not ([string]::IsNullOrEmpty($controllers[$i].CopyToSender))) {
		$copyTo = "..\..\..\..\gammafe\projects\gamma-lib\src\lib\services\"
		$copyTo = $copyTo.Replace("[LowerCaseController]", $ControllerNameLower)
		Write-Host ("Copie du fichier TS depuis " + ($TSServicesAddress + $ControllerNameLower + '-http.service.ts') + " vers " + $copyTo) -ForegroundColor Green
		Copy-Item -path ($TSServicesAddress + $ControllerNameLower + '-http.service.ts') -destination $copyTo
		Write-Host ("Copie du fichier TS terminé`n`n")
    }
}