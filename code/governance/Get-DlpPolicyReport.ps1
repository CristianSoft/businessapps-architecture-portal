<#
.SYNOPSIS
    Exports all Power Platform DLP policies and their connector classifications to CSV.

.DESCRIPTION
    For each DLP policy: name, environment scope (all / include / exclude), environments,
    and every connector with its group (Confidential = Business, General = Non-business, Blocked).
    The output feeds the monthly governance review.

.EXAMPLE
    ./Get-DlpPolicyReport.ps1 -OutputPath ./reports/dlp.csv

.NOTES
    Author: Engineer Verduga
    Requires: Microsoft.PowerApps.Administration.PowerShell
#>
[CmdletBinding()]
param(
    [Parameter()] [string] $OutputPath = './dlp-policy-report.csv'
)

$ErrorActionPreference = 'Stop'
Import-Module Microsoft.PowerApps.Administration.PowerShell
Add-PowerAppsAccount | Out-Null

$groupNames = @{ 'Confidential' = 'Business'; 'General' = 'Non-business'; 'Blocked' = 'Blocked' }
$rows = [System.Collections.Generic.List[object]]::new()

foreach ($policy in Get-DlpPolicy | Select-Object -ExpandProperty value) {
    $envNames = ($policy.environments | ForEach-Object { $_.name }) -join '; '
    foreach ($group in $policy.connectorGroups) {
        foreach ($connector in $group.connectors) {
            $rows.Add([pscustomobject]@{
                PolicyName     = $policy.displayName
                EnvironmentType = $policy.environmentType   # AllEnvironments | OnlyEnvironments | ExceptEnvironments
                Environments   = $envNames
                ConnectorName  = $connector.name
                ConnectorId    = $connector.id
                Classification = $groupNames[$group.classification]
                PolicyModified = $policy.lastModifiedTime
            })
        }
    }
}

$dir = Split-Path -Parent $OutputPath
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
$rows | Sort-Object PolicyName, Classification, ConnectorName | Export-Csv -Path $OutputPath -NoTypeInformation -Encoding utf8

$summary = $rows | Group-Object PolicyName, Classification | Select-Object Name, Count
$summary | Format-Table -AutoSize
Write-Host "Report written to $OutputPath ($($rows.Count) rows)." -ForegroundColor Green
