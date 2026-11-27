<#
.SYNOPSIS
    Creates Power Platform environments from a JSON definition (idempotent).

.DESCRIPTION
    Reads environments.json, checks which environments already exist (by name) and creates the
    missing ones with the Power Platform CLI, applying the security group, region, currency,
    language and Dynamics 365 app templates.

.EXAMPLE
    ./New-PowerPlatformEnvironments.ps1 -DefinitionPath ./environments.json -WhatIf

.NOTES
    Author: Engineer Verduga
    Requires: pac CLI authenticated as a Power Platform administrator.
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter()] [string] $DefinitionPath = (Join-Path $PSScriptRoot 'environments.json')
)

$ErrorActionPreference = 'Stop'

if (-not (Get-Command pac -ErrorAction SilentlyContinue)) {
    throw 'Power Platform CLI (pac) not found. Install it from https://aka.ms/PowerPlatformCLI'
}

$definition = Get-Content -Raw -Path $DefinitionPath | ConvertFrom-Json
$defaults   = $definition.defaults

function Get-OrDefault($value, $fallback) { if ($null -ne $value -and "$value" -ne '') { $value } else { $fallback } }

Write-Host 'Reading existing environments...' -ForegroundColor Cyan
$existing = (pac admin list --json | ConvertFrom-Json) | ForEach-Object { $_.DisplayName }

foreach ($envDef in $definition.environments) {
    if ($existing -contains $envDef.name) {
        Write-Host "  = $($envDef.name) already exists, skipping." -ForegroundColor DarkGray
        continue
    }

    $pacArgs = @(
        'admin', 'create',
        '--name', $envDef.name,
        '--type', $envDef.type,
        '--domain', $envDef.domain,
        '--region', (Get-OrDefault $envDef.region $defaults.region),
        '--currency', (Get-OrDefault $envDef.currency $defaults.currency),
        '--language', (Get-OrDefault $envDef.language $defaults.language),
        '--security-group-id', $envDef.securityGroupId
    )
    if ($envDef.templates) { $pacArgs += @('--templates', $envDef.templates) }

    if ($PSCmdlet.ShouldProcess($envDef.name, "pac $($pacArgs -join ' ')")) {
        Write-Host "  + Creating $($envDef.name) ($($envDef.type))..." -ForegroundColor Green
        & pac @pacArgs
        if ($LASTEXITCODE -ne 0) { throw "Failed to create environment $($envDef.name)" }
    }
}

Write-Host 'Done. Remember to enable Managed Environments and add each environment to its environment group.' -ForegroundColor Cyan
