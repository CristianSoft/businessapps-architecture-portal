# 04 · Power Platform Governance

> **Purpose:** a governance model that lets an organisation scale makers, apps, flows and agents safely. Governance is designed as a product with an owner, a roadmap and users, not as a set of restrictions bolted on later.

## 1. Governance operating model

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    CoE["Center of Excellence<br/>platform owners · architects ·<br/>security · champions"]:::accent
    CoE --> POL["Policies<br/>environments · DLP ·<br/>sharing · agents"]
    CoE --> MON["Monitoring<br/>inventory · usage ·<br/>cost · risk"]
    CoE --> NUR["Nurture<br/>training · community ·<br/>templates · office hours"]
    CoE --> SUP["Support<br/>intake · reviews ·<br/>escalation"]
    POL & MON & NUR & SUP --> MAK(["Makers · pro developers · agent builders"])
```

## 2. Environment strategy

The environment is the primary governance boundary. My default topology:

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    subgraph Z1["ZONE 1 · PERSONAL PRODUCTIVITY"]
        DEF["Default environment<br/>renamed 'Personal Productivity'<br/>strict DLP · no premium"]
        DEVP["Developer environments<br/>per maker · auto-cleanup"]
    end
    subgraph Z2["ZONE 2 · TEAM / DEPARTMENT"]
        TEAM["Department environments<br/>Managed · moderate DLP"]
    end
    subgraph Z3["ZONE 3 · ENTERPRISE / CRITICAL"]
        DEV["DEV"] --> TEST["TEST / UAT"] --> PROD["PROD"]:::accent
    end
    DEVP -. promote via intake .-> TEAM
    TEAM -. promote via intake .-> DEV
```

| Zone | Who | Controls |
|---|---|---|
| 1 · Personal productivity | Every licensed user | Business-only DLP (Microsoft 365 connectors), sharing limits, no custom connectors, **routing of new makers to personal developer environments** |
| 2 · Team / department | Champions, citizen developers | Managed Environments, solution checker enforcement, sharing to security groups only, maker welcome content |
| 3 · Enterprise | IT / partner pro developers | DEV → TEST → PROD with pipelines, no direct changes in production, IP firewall, customer-managed keys where required |

**Naming convention:** `<org>-<bu>-<app>-<stage>`, for example `ctso-fin-ap-automation-prod`.

## 3. Data loss prevention (DLP) policies

DLP classifies connectors as **Business**, **Non-business** or **Blocked**, and connectors from different groups cannot be combined in one app or flow.

| Policy | Scope | Business | Non-business | Blocked |
|---|---|---|---|---|
| Tenant baseline | All environments | — | Default group | Known risky connectors (social media, consumer file sharing) |
| Personal productivity | Default + developer | Office 365, SharePoint, Teams, Outlook, Approvals | Everything else | HTTP, custom connectors |
| Enterprise | Zone 3 | Dataverse, SQL, approved custom connectors, HTTP with endpoint filtering | — | Consumer services |

Advanced DLP features I use:

- **Connector action control**: allow "read" but block "delete" actions.
- **Endpoint filtering**: restrict HTTP, SQL and SharePoint connectors to approved URLs or servers.
- **Custom connector URL patterns**: allow only `https://api.contoso.com/*`.
- **Copilot Studio agent DLP**: control knowledge sources, channels, HTTP and authentication requirements for agents.

## 4. Managed Environments

Managed Environments is the premium governance feature set. I enable it on every Zone 2 and Zone 3 environment.

| Capability | What it gives you |
|---|---|
| Limit sharing | Block sharing with Everyone; cap the number of users |
| Weekly usage insights | Digest email to admins |
| Data policies view | Visibility of applied DLP |
| Pipelines | Built-in Power Platform Pipelines |
| Solution checker enforcement | Block or warn on import of solutions with critical issues |
| Maker welcome content | A custom onboarding message with links to guidance |
| IP firewall / IP cookie binding | Network-level access restrictions |
| Customer-managed keys | Encryption with keys you control |
| Environment groups and rules | Apply settings consistently across many environments |

## 5. Governing agents

Agents add new risks: they act, they read broad knowledge, and they can be published to external channels. Additional controls:

1. **Who can create agents**: Copilot Studio author security groups and environment routing.
2. **Agent DLP**: block unauthenticated agents, restrict knowledge sources (for example, no public websites in HR agents), restrict publishing channels.
3. **Agent inventory**: the PPAC and Microsoft 365 admin center agent inventories, and the agent registry in Agent 365.
4. **Agent identity**: register agents with Microsoft Entra Agent ID so that Conditional Access, access reviews and lifecycle workflows apply.
5. **Data protection**: Purview sensitivity labels on knowledge, DLP for Copilot, DSPM for AI.
6. **Audit**: Copilot and agent interactions in the Purview audit log; Copilot Studio conversation transcripts stored in Dataverse with retention.

## 6. Centre of Excellence (CoE) toolkit

The CoE Starter Kit, together with the native inventory in the Power Platform admin center, gives:

- **An inventory** of environments, apps, flows, agents, connectors and makers.
- **Compliance processes**: business justification requests for widely shared or orphaned assets.
- **Clean-up**: archive inactive apps and flows; reassign or delete orphaned resources.
- **Nurture**: maker onboarding, champions programme, templates.

## 7. Governance metrics

| Metric | Healthy signal |
|---|---|
| % of production assets in Managed Environments | > 95 % |
| % of production deployments via pipelines | 100 % |
| Orphaned apps, flows and agents | Trending to zero |
| Assets shared with Everyone | Zero outside approved cases |
| DLP violations blocked per month | Visible and explained, not rising |
| Agents with a named owner and an evaluation set | 100 % |

## 8. Implementation roadmap

| Month | Deliverable |
|---|---|
| 1 | Tenant settings review, rename default environment, baseline DLP, admin roles via PIM |
| 2 | Environment strategy, Managed Environments, environment routing, CoE inventory |
| 3 | Pipelines, solution checker enforcement, maker onboarding content |
| 4 | Agent governance: author groups, agent DLP, Entra Agent ID, Purview DSPM for AI |
| 5+ | Champions programme, quarterly governance review, cost management |

A step-by-step setup guide is in [technical/implementation-guides/environment-strategy-setup.md](../technical/implementation-guides/environment-strategy-setup.md), and the audit scripts are in [code/governance/](../code/governance/).

## References

- Power Platform guidance, adoption and governance: `learn.microsoft.com/power-platform/guidance/adoption`
- Managed Environments: `learn.microsoft.com/power-platform/admin/managed-environment-overview`
- DLP policies: `learn.microsoft.com/power-platform/admin/wp-data-loss-prevention`
- Copilot Studio security and governance: `learn.microsoft.com/microsoft-copilot-studio/security-and-governance`

*Engineer Verduga*
