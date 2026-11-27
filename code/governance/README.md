# Governance Scripts

| Script | Purpose |
|---|---|
| [New-PowerPlatformEnvironments.ps1](New-PowerPlatformEnvironments.ps1) | Creates environments from [environments.json](environments.json) with the Power Platform CLI; idempotent (skips existing environments) |
| [Get-DlpPolicyReport.ps1](Get-DlpPolicyReport.ps1) | Exports every DLP policy, its scope and connector classification to CSV for governance reviews |
| [Get-OrphanedResources.ps1](Get-OrphanedResources.ps1) | Finds apps and flows whose owner no longer exists in Entra ID |

## Prerequisites

```powershell
# Power Platform CLI (pac) — https://aka.ms/PowerPlatformCLI
pac auth create --name admin --deviceCode

# Admin PowerShell modules
Install-Module Microsoft.PowerApps.Administration.PowerShell -Scope CurrentUser
Install-Module Microsoft.Graph.Users -Scope CurrentUser
```

Run with an account that has the **Power Platform Administrator** role, activated just in time through PIM.

*Engineer Verduga*
