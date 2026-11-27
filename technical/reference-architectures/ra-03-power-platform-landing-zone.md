# RA-03 · Power Platform Landing Zone

> A ready-to-scale foundation for Power Platform and Dynamics 365: tenant settings, environment topology, identity, network, DLP, monitoring and the Azure resources that Business Applications depend on.

## 1. Landing zone overview

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    subgraph TEN["TENANT"]
        TS["Tenant settings<br/>env creation restricted ·<br/>trial limits · tenant isolation"]
        DLP["DLP policies<br/>baseline · zone-based"]
        ADM["Admin roles via PIM<br/>Power Platform admin ·<br/>D365 admin"]
    end
    subgraph ENVS["ENVIRONMENT GROUPS (MANAGED)"]
        G1["Personal productivity<br/>default + developer"]
        G2["Departmental"]
        G3["Enterprise apps<br/>DEV · TEST · PROD"]:::accent
    end
    subgraph AZ["AZURE SUBSCRIPTION · BUSINESS APPS"]
        VNET["VNet + subnet delegation<br/>(Power Platform VNet support)"]
        KV["Key Vault"]
        AI["Application Insights /<br/>Log Analytics"]
        INT["Integration services<br/>APIM · Service Bus · Functions"]
    end
    TS --> ENVS
    DLP --> ENVS
    G3 --> VNET
    G3 --> KV
    G3 --> AI
    G3 --> INT
```

## 2. Design areas

| Design area | Decision | Implementation |
|---|---|---|
| Tenant settings | Only admins create production and sandbox environments; developer environments are allowed | PPAC → Settings → Tenant settings |
| Environment routing | New makers land in their own developer environment | Environment routing + environment group |
| Environment groups | One group per zone, with rules (sharing limits, solution checker, Copilot features, backup retention) | PPAC environment groups and rules |
| Identity | Environment security groups; Entra group teams; PIM for admins | Entra ID + Dataverse teams |
| Tenant isolation | Block inbound and outbound cross-tenant connections, with an allowlist | Tenant isolation policy |
| Network | Subnet delegation so plug-ins and connectors reach private resources; IP firewall for PROD | Power Platform VNet support + IP firewall |
| Data protection | Customer-managed keys for regulated environments | Managed Environments + Key Vault |
| Monitoring | App Insights export for Dataverse, Copilot Studio and Power Automate; tenant-level analytics | Data export to App Insights |
| Cost | Pay-as-you-go linked to an Azure subscription for spiky workloads; capacity alerts | Billing policies |

## 3. Environment matrix

| Environment | Type | Managed | Dataverse | Security group | Notes |
|---|---|---|---|---|---|
| Personal Productivity | Default | Yes | Yes | All users | Renamed default; strict DLP |
| dev-<maker> | Developer | Yes | Yes | Owner | Auto-delete after 90 days inactive |
| ctso-crm-dev | Sandbox | Yes | Yes + D365 apps | CRM developers | Unmanaged solutions |
| ctso-crm-test | Sandbox | Yes | Yes + D365 apps | Testers | Managed only |
| ctso-crm-prod | Production | Yes | Yes + D365 apps | CRM users | IP firewall, CMK, pipelines only |
| ctso-pipelines-host | Production | Yes | Yes | ALM admins | Hosts Power Platform Pipelines |

## 4. Automation

The landing zone is provisioned with scripts in [code/governance/](../../code/governance/) and [code/infrastructure/](../../code/infrastructure/):

- `New-PowerPlatformEnvironments.ps1`: creates environments from a JSON definition with `pac admin create`.
- `Get-DlpPolicyReport.ps1`: exports DLP policies and connector classifications for review.
- `main.bicep`: the Azure side (Key Vault, App Insights, Service Bus, Function App, VNet with delegated subnet).

## 5. Validation checklist

- [ ] Default environment renamed and restricted.
- [ ] Only admins create production environments.
- [ ] Every environment belongs to an environment group with rules.
- [ ] Baseline DLP covers all environments; no environment without policy.
- [ ] Admin roles are eligible (PIM), not permanent.
- [ ] App Insights receives telemetry from PROD.
- [ ] Tenant isolation enabled with an explicit allowlist.

*Engineer Verduga*
