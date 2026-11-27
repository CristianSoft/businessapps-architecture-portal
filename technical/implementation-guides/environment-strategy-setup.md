# Guide · Environment Strategy Setup

**Outcome:** a zone-based environment strategy with routing, environment groups, Managed Environments and DLP.
**Prerequisites:** Power Platform administrator role (activated through PIM), the Power Platform CLI, and Microsoft Entra security groups created.

## Step 1 · Tenant settings

In **Power Platform admin center → Settings → Tenant settings**:

| Setting | Value |
|---|---|
| Production and sandbox environment assignments | Only specific admins |
| Developer environment assignments | Everyone |
| Trial environments | Only specific admins |
| Tenant isolation | On, with an allowlist of partner tenants |
| Weekly digest | On |

## Step 2 · Rename and restrict the default environment

1. Rename the default environment to **Personal Productivity**.
2. Apply the **Personal productivity** DLP policy (Microsoft 365 connectors in Business; HTTP and custom connectors blocked).
3. Enable Managed Environments with a sharing limit (no "Everyone", maximum 20 users).

## Step 3 · Environment groups and rules

Create three groups: `Zone1-Personal`, `Zone2-Departmental`, `Zone3-Enterprise`.

| Rule | Zone 1 | Zone 2 | Zone 3 |
|---|---|---|---|
| Sharing limits | Security groups only, max 20 | Security groups only | Security groups only |
| Solution checker | Warn | Block | Block |
| Usage insights | On | On | On |
| Maker welcome content | On | On | — |
| Backup retention | 7 days | 14 days | 28 days |
| Generative AI features | On | On | On, after review |

## Step 4 · Environment routing

Enable **Environment routing** to the `Zone1-Personal` group so that every new maker gets a personal developer environment instead of building in the default environment.

## Step 5 · Create enterprise environments with the CLI

```powershell
# Requires: pac CLI authenticated as a Power Platform admin
pac admin create --name "ctso-crm-dev"  --type Sandbox    --region unitedstates --currency USD --language 1033 --domain ctsocrmdev  --security-group-id <dev-group-id>
pac admin create --name "ctso-crm-test" --type Sandbox    --region unitedstates --currency USD --language 1033 --domain ctsocrmtest --security-group-id <test-group-id>
pac admin create --name "ctso-crm-prod" --type Production --region unitedstates --currency USD --language 1033 --domain ctsocrm     --security-group-id <prod-group-id>
```

To create them from a JSON definition instead, use [code/governance/New-PowerPlatformEnvironments.ps1](../../code/governance/New-PowerPlatformEnvironments.ps1).

## Step 6 · DLP policies

Create the zone policies (see [docs/04](../../docs/04-power-platform-governance.md#3-data-loss-prevention-dlp-policies)), then export them for review:

```powershell
./code/governance/Get-DlpPolicyReport.ps1 -OutputPath ./reports/dlp.csv
```

## Step 7 · Pipelines host

1. Create `ctso-pipelines-host` (Production, Managed).
2. Install the Power Platform Pipelines application.
3. Register DEV, TEST and PROD as target environments; create a pipeline with stages TEST → PROD and require pre-deployment approval for PROD.

## Step 8 · Validate

Run through the checklist in [RA-03 §5](../reference-architectures/ra-03-power-platform-landing-zone.md#5-validation-checklist).

*Engineer Verduga*
