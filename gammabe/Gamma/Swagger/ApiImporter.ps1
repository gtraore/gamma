### <summary>
### Importateur d'api à partir d'un fichier swagger.
### </summary>
class ApiImporter {
    [string]$FilePath
    [string]$WebApplicationName
    [string]$ApiManagementResourceName
    [string]$ApiPath
    [string[]]$ProductNames
    
    ### <summary>
    ### Créer un fichier .npmrc pour ajouter le jeton de connexion vers un flux npm interne.
    ### </summary>
    Import([string]$filePath, [string]$webApplicationName, [string]$apiManagementResourceName, [string]$apiPath, [string[]]$productNames) {
        Write-Host "###############################  Context  ###############################"
        Write-Host "Fichier à importer : $filePath"
        Write-Host "Application web cible : $webApplicationName"
        Write-Host "Api Management cible : $apiManagementResourceName"
        Write-Host "Suffix de l'Api : $apiPath"
        Write-Host "Attaché aux produits :"
        $productNames | ForEach-Object {
            Write-Host "                       $_"
        }
        Write-Host "#########################################################################"

        $this.ValidatePrerequisites($filePath, $webApplicationName, $apiManagementResourceName, $productNames)

        $importedHostName = $this.GetImportedHostName($filePath)
        $webApplicationHostName = $this.GetWebApplicationHostName([string]$webApplicationName)
        $context = $this.GetApiManagementContext([string]$apiManagementResourceName)
        $this.RemoveExistentApi($context, $apiPath)
        $apiId = $this.ImportApi($context, $filePath, $apiPath, $importedHostName, $webApplicationHostName)
        $this.AttachToProducts([string[]]$productNames, [string]$apiId)
        Write-Host
        Write-Host
        Write-Host "Importation complété avec succès." -ForegroundColor Green
    }

    ValidatePrerequisites([string]$filePath, [string]$webApplicationName, [string]$apiManagementResourceName, [string[]]$productNames) {
        if (!(Test-Path $filePath)) {
            throw "Le fichier '$filePath' n'existe pas ou n'est pas accèssible."
        }

        $webApplication = Get-AzureRmResource | Where-Object { $_.Name -eq $webApplicationName }
        if (!$webApplication) {
            throw "L'application web '$webApplicationName' n'existe pas."
        }

        $apiManagement = Get-AzureRmResource | Where-Object { 
            $_.Name -eq $apiManagementResourceName
        }
        if (!$apiManagement) {
            throw "Le gestionnaire d'API '$apiManagementResourceName' n'existe pas."
        }

        $context = New-AzureRmApiManagementContext -ResourceGroupName $apiManagement.ResourceGroupName -ServiceName $apiManagement.Name
        $productNames | ForEach-Object {
            $product = Get-AzureRmApiManagementProduct -Context $context -Title $_.ToLower()
            if ($product -eq $null) {
                throw "Le produit '$_' n'existe pas dans le gestionnaire d'Api."
            }
        }

    }

    ### <summary>
    ### Obtient la valeur de l'attribut 'host' qui se retrouve dans le fichier swagger.
    ### </summary>
    hidden [string] GetImportedHostName([string]$filePath) {
        Write-Host
        Write-Host
        Write-Host "Récupération de la valeur de l'attribut 'host' à l'intérieur du fichier swagger."
        $stream = Get-Content $filePath -raw -Encoding UTF8
        $searchPattern = "\""host\""\:\s{0,1}\""(?<hostName>[\w\d\:]*)\"""
        $matches = [regex]::match($stream, $searchPattern)
        if ($matches.Success) {
            $hostName = $matches.Groups["hostName"].value
        }
        else {
            throw "L'attribut 'host' n'existe pas dans le fichier."
        }
        Write-Host "Nom d'hôte trouvé : $hostName."
        return $hostName
    }

    ### <summary>
    ### Obtient le nom d'hôte par défaut de l'application web.
    ### </summary>
    hidden [string] GetWebApplicationHostName([string]$webApplicationName) {
        Write-Host
        Write-Host
        Write-Host "Récupération du nom d'hôte par défaut de l'application web."
        $webApplication = Get-AzureRmWebApp -Name $webApplicationName
        Write-Host "Nom d'hôte trouvé : $($webApplication.DefaultHostName)."
        return $webApplication.DefaultHostName
    }

    ### <summary>
    ### Obtient la ressource Api Management d'Azure.
    ### </summary>
    hidden [Object] GetApiManagement([string]$apiManagementResourceName) {
        Write-Host
        Write-Host
        Write-Host "Récupération l'Api Management."
        return Get-AzureRmResource | Where-Object { 
            $_.Name -eq $apiManagementResourceName
        } | Select-Object -First 1
    }

    ### <summary>
    ### Obtient un context d'Api Management.
    ### </summary>
    hidden [Object] GetApiManagementContext([string]$apiManagementResourceName) {
        $apiManagement = $this.GetApiManagement($apiManagementResourceName)
        return New-AzureRmApiManagementContext -ResourceGroupName $apiManagement.ResourceGroupName -ServiceName $apiManagement.Name
    }

    ### <summary>
    ### Supprimer l'Api qui a le chemin spécifié de L'Api Management s'il existe.
    ### </summary>
    hidden RemoveExistentApi([Object]$context, [string]$apiPath) {
        $apis = Get-AzureRmApiManagementApi -Context $context
        $api = $apis | Where-Object { $_.Path -eq $apiPath }
        if ($api -ne $null) {
            Write-Host
            Write-Host
            Write-Host "Suppression l'Api qui a le chemin $apiPath."
            Remove-AzureRmApiManagementApi -Context $context -ApiId $api.ApiId
        }
    }

    ### <summary>
    ### Importe l'Api à partir du fichier swagger à l'intérieur de l'Api Management
    ### </summary>
    hidden [string] ImportApi([Object]$context, [string]$filePath, [string]$apiPath, [string]$importedHostName, [string]$webApplicationHostName) {
        Write-Host
        Write-Host
        Write-Host "Importation de l'Api à partir du fichier swagger."
        $api = Import-AzureRmApiManagementApi -Context $context -SpecificationFormat "Swagger" -SpecificationPath $filePath -Path $apiPath
        $this.SetApiHostName($context, $api, $importedHostName, $webApplicationHostName)
        return $api.ApiId
    }

    ### <summary>
    ### Modifie le nom d'hôte qui a été importé du fichier swagger par celui de l'application web.
    ### </summary>
    hidden SetApiHostName([Object]$context, [Object]$api, [string]$importedHostName, [string]$webApplicationHostName) {
        $apiServiceUrl = $api.ServiceUrl -replace $importedHostName, $webApplicationHostName
        Set-AzureRmApiManagementApi -Context $context -ApiId $api.ApiId -Name $api.Name -Protocols $api.Protocols -Description $api.Description -Path $api.Path -ServiceUrl $apiServiceUrl
    }

    ### <summary>
    ### Attache l'Api aux produits spécifiés.
    ### </summary>
    hidden AttachToProducts([string[]]$productNames, [string]$apiId) {
        $productNames | ForEach-Object {
            Write-Host "Attachement au produit $_."
            Add-AzureRmApiManagementApiToProduct -Context $context -ApiId $apiId -ProductId $_.ToLower()
        }
    }
}
