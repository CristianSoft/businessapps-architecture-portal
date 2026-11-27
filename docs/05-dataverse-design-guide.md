# 05 · Dataverse Design Guide

> **Purpose:** practical rules for modelling data, security and business logic in Microsoft Dataverse, the shared data platform under Dynamics 365 customer engagement apps, Power Apps, Power Pages and Copilot Studio.

## 1. Dataverse in the architecture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    APPS["Model-driven · canvas ·<br/>code apps · Power Pages"] --> API
    AG["Copilot Studio agents"] --> API
    INT["Integrations<br/>Web API · SDK · connectors"] --> API
    API["Dataverse API layer<br/>Web API (OData v4) · Organization service"]:::accent
    API --> PIPE["Event pipeline<br/>validation → pre-op →<br/>main op → post-op"]
    PIPE --> STORE[("Storage<br/>Azure SQL · blob ·<br/>Cosmos (elastic) · log")]
    PIPE --> EVT["Events<br/>webhooks · Service Bus ·<br/>Event Hubs · business events"]
    STORE --> LINK["Synapse Link /<br/>Fabric link"]
```

## 2. Table type selection

| Type | Use when | Limits / notes |
|---|---|---|
| **Standard** | Transactional business data with relationships and full security | Default choice |
| **Activity** | Things that happen at a point in time (email, call, task) and appear on the timeline | Inherits activity fields; party lists |
| **Virtual** | Data stays in the source (F&O, SQL, SharePoint); you need it in apps without copying | No offline; limited security and auditing; latency depends on the source |
| **Elastic** | Very high volume and write throughput (IoT, logs, events); flexible schema | Built on Cosmos DB; limited relationships; no business rules or rollups |
| **Native table in F&O via dual-write** | ERP master data must be in sync in near real time | Covered in the F&O integration repo |

## 3. Modelling rules

1. **Use standard tables first** (account, contact, product, case and so on). Extend them with columns rather than duplicating them.
2. **Model the business, not the integration**: create no tables that just mirror external payloads.
3. **Relationships**: 1:N with the right cascade behaviour (`Referential`, `Restrict Delete`, `Cascade` for owned child rows). Use N:N only when no attributes sit on the relationship; otherwise use an explicit intersect table.
4. **Choice versus lookup**: use a choice for stable lists managed by IT and a lookup to a reference table for lists the business maintains or that need attributes.
5. **Alternate keys** for every table populated by integration, so that upserts are idempotent.
6. **Naming**: one solution publisher prefix (for example `ctso_`), singular table names, and business-friendly display names. Descriptions are mandatory because Copilot and agents use them.
7. **Columns built for AI**: prompt columns, row summaries and clear descriptions make data understandable to Copilot.

### Example model: field service extension

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
erDiagram
    ACCOUNT ||--o{ CTSO_ASSET : owns
    CTSO_ASSET ||--o{ CTSO_INSPECTION : "is inspected by"
    CTSO_INSPECTION ||--o{ CTSO_FINDING : records
    CTSO_FINDING }o--|| CTSO_FINDINGTYPE : "classified as"
    CTSO_INSPECTION }o--|| SYSTEMUSER : "performed by"
    CTSO_ASSET {
        string ctso_assettag PK "alternate key"
        string ctso_name
        choice ctso_status
        date ctso_installdate
    }
    CTSO_INSPECTION {
        string ctso_inspectionnumber "autonumber"
        datetime ctso_scheduledon
        choice ctso_result
        string ctso_aisummary "prompt column"
    }
    CTSO_FINDING {
        string ctso_description
        choice ctso_severity
        image ctso_photo
    }
```

## 4. Security model

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    ENV["Environment security group<br/>who can access at all"] --> BU["Business units<br/>data partition hierarchy"]
    BU --> ROLE["Security roles<br/>privilege × access level<br/>(user · BU · parent:child · org)"]:::accent
    ROLE --> TEAM["Teams<br/>owner · access · Entra group teams"]
    TEAM --> SHARE["Record sharing<br/>exceptions only"]
    ROLE --> FLS["Column security profiles<br/>sensitive fields"]
    ROLE --> HIER["Hierarchy security<br/>manager / position"]
```

Rules:

- **Design business units around data access, not the org chart.** Keep the hierarchy flat.
- **Use Entra ID group teams** so that membership is managed in Entra, not in Dataverse.
- **Matrix data access** (modernised business units): users can hold roles in business units other than their own, so you need fewer artificial BUs.
- **Record sharing is for exceptions.** Heavy sharing (the POA table growing past millions of rows) is a performance smell.
- **Column security** for PII and financial fields. Remember that agents and Copilot respect it.
- **Least-privilege custom roles.** Never grant System Administrator to an integration identity. Use application users with dedicated roles.

## 5. Where to put business logic

| Need | Mechanism | Runs | Notes |
|---|---|---|---|
| Show/hide, set required, default values on a form | Business rules or Power Fx (client) | Client | No code; limited |
| Calculated value from the same row | Formula column (Power Fx) | Server, on read | Preferred over legacy calculated columns |
| Aggregates over child rows | Rollup column | Async (hourly) | Or a plug-in for real time |
| Validation that must always run | Plug-in (pre-validation / pre-operation) | Server, synchronous | Runs for every API, app and integration |
| Side effects after save | Plug-in post-operation (async) or Power Automate | Server | Prefer async for anything slow |
| Reusable business operation | Custom API (+ plug-in) | Server | Callable from apps, flows, agents, integrations |
| Long-running or external work | Azure Functions via Service Bus | Azure | Keeps the pipeline under the 2-minute limit |
| Guided process | Business process flow | Client + server | Stages, steps, branching |
| Low-code server logic | Power Fx low-code plug-ins | Server | Good for simple synchronous logic |

> **Golden rule:** logic that must hold no matter how the data arrives (app, API, import, agent) goes **on the server**, in a plug-in or custom API, never only in the form.

## 6. Performance and limits

| Limit | Value / guidance |
|---|---|
| Service protection API limits | Per user per 5 minutes: 6,000 requests, 20 minutes combined execution time, 52 concurrent requests. Handle `429` with `Retry-After`. |
| Plug-in timeout | 2 minutes for synchronous execution. |
| Batch | `ExecuteMultiple` up to 1,000 requests; `CreateMultiple` / `UpdateMultiple` / `UpsertMultiple` for bulk throughput. |
| Query | Use `$select` on every query; avoid leading-wildcard `like`; index through alternate keys or Dataverse search. |
| Capacity | Database, file and log capacity are separate. Move attachments to file and image columns, and audit retention to the log. |

## 7. Data lifecycle

- **Auditing** on by default for sensitive tables, with a retention period.
- **Long-term retention** (Dataverse long-term data retention) for closed records that must be kept but rarely read.
- **Bulk delete jobs** for temporary data.
- **Synapse Link / Fabric link** for analytics. Never run reporting workloads against the transactional API.

## 8. Dataverse for AI

- **Dataverse search** must be enabled for Copilot and agents to query tables well.
- **Glossary and synonyms** for Copilot Studio Dataverse knowledge.
- **Prompt columns** generate AI content per row (for example a risk summary) using AI Builder prompts.
- **Row summaries** give a configurable Copilot summary on forms.
- **The Dataverse MCP server** exposes tables and operations as MCP tools to agents (Copilot Studio, Foundry, GitHub Copilot), governed by the same security model.

## References

- Dataverse developer guide: `learn.microsoft.com/power-apps/developer/data-platform`
- Security concepts: `learn.microsoft.com/power-platform/admin/wp-security-cds`
- Service protection API limits: `learn.microsoft.com/power-apps/developer/data-platform/api-limits`
- Elastic tables: `learn.microsoft.com/power-apps/maker/data-platform/create-edit-elastic-tables`

*Engineer Verduga*
