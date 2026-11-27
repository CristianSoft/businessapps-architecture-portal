<#
.SYNOPSIS
    Finds canvas apps and cloud flows whose owner no longer exists in Microsoft Entra ID.

.DESCRIPTION
    Orphaned resources are a governance and continuity risk: nobody can maintain them and
    their connections may break. The script lists them so they can be reassigned or retired.

.NOTES
    Author: Engineer Verduga
    Requires: Microsoft.PowerApps.Administration.PowerShell, Microsoft.Graph.Users
#>
[CmdletBinding()]
param(
    [Parameter()] [string] $OutputPath = './orphaned-resources.csv'
)

$ErrorActionPreference = 'Stop'
Import-Module Microsoft.PowerApps.Administration.PowerShell
Import-Module Microsoft.Graph.Users
Add-PowerAppsAccount | Out-Null
Connect-MgGraph -Scopes 'User.Read.All' -NoWelcome

$userCache = @{}
function Test-UserExists([string] $objectId) {
    if ([string]::IsNullOrWhiteSpace($objectId)) { return $false }
    if (-not $userCache.ContainsKey($objectId)) {
        try   { Get-MgUser -UserId $objectId -Property Id | Out-Null; $userCache[$objectId] = $true }
        catch { $userCache[$objectId] = $false }
    }
    return $userCache[$objectId]
}

$results = foreach ($ppEnv in Get-AdminPowerAppEnvironment) {
    foreach ($app in Get-AdminPowerApp -EnvironmentName $ppEnv.EnvironmentName) {
        if (-not (Test-UserExists $app.Owner.id)) {
            [pscustomobject]@{ Environment = $ppEnv.DisplayName; Type = 'Canvas app'; Name = $app.DisplayName; Id = $app.AppName; OwnerId = $app.Owner.id }
        }
    }
    foreach ($flow in Get-AdminFlow -EnvironmentName $ppEnv.EnvironmentName) {
        if (-not (Test-UserExists $flow.CreatedBy.userId)) {
            [pscustomobject]@{ Environment = $ppEnv.DisplayName; Type = 'Cloud flow'; Name = $flow.DisplayName; Id = $flow.FlowName; OwnerId = $flow.CreatedBy.userId }
        }
    }
}

$results | Export-Csv -Path $OutputPath -NoTypeInformation -Encoding utf8
Write-Host "Found $(@($results).Count) orphaned resources. Report: $OutputPath" -ForegroundColor Yellow
