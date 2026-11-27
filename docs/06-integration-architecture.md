# 06 · Integration Architecture for Business Applications

> **Purpose:** how Dynamics 365 and Power Platform exchange data and events with the rest of the enterprise. This is the overview; detailed Finance & Operations patterns live in the *d365fo-integration-patterns* repository.

## 1. Integration reference architecture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    subgraph BA["BUSINESS APPLICATIONS"]
        DV["Dataverse /<br/>D365 CE"]
        FO["D365 F&amp;O"]
    end
    subgraph AIS["AZURE INTEGRATION SERVICES"]
        APIM["API Management<br/>facade · security · throttling"]:::accent
        LA["Logic Apps<br/>orchestration · B2B"]
        SB["Service Bus<br/>queues · topics"]
        EG["Event Grid<br/>event routing"]
        FN["Functions<br/>transformation · custom logic"]
    end
    subgraph EXT["ENTERPRISE &amp; PARTNERS"]
        SAP["SAP / legacy ERP"]
        SF["SaaS (Salesforce, ServiceNow)"]
        ONP["On-premises systems"]
        B2B["Partners (EDI, SFTP)"]
    end
    DV <--> APIM
    FO <--> APIM
    DV -->|webhook / SB endpoint| SB
    FO -->|business events| EG
    APIM <--> LA
    SB --> FN
    EG --> LA
    LA <--> SAP & SF
    LA <-->|on-prem data gateway| ONP
    LA <--> B2B
```

## 2. Integration styles

| Style | When | Business Apps implementation |
|---|---|---|
| **Synchronous request/response** | The user is waiting; small payloads; read or validated write | Dataverse Web API, F&O OData / custom services, behind APIM |
| **Asynchronous messaging** | Reliable delivery, decoupling, load levelling | Dataverse → Service Bus (service endpoint), F&O business events → Service Bus |
| **Event notification / pub-sub** | Several consumers interested in a change | Event Grid, Service Bus topics, Dataverse webhooks |
| **Batch / bulk** | High volumes, periodic | F&O Data management (DMF) package API, Dataverse bulk APIs, Azure Data Factory |
| **Data virtualisation** | Read in place, no copy | Dataverse virtual tables, F&O virtual entities |
| **Data synchronisation** | Two systems must hold the same records | Dual-write (F&O ↔ Dataverse), change tracking + upsert |
| **Analytical export** | Reporting / AI over large data | Synapse Link / Fabric link for Dataverse and F&O |

## 3. Choosing the integration style

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TD
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    A{"Is a user waiting<br/>for the answer?"} -->|yes| B{"Must the data<br/>be copied?"}
    B -->|no| VT["Virtual table /<br/>real-time API call"]:::accent
    B -->|yes| SYNC["Synchronous API<br/>via APIM"]:::accent
    A -->|no| C{"Volume per run?"}
    C -->|"&gt; 10k records<br/>periodic"| BATCH["Batch: DMF package /<br/>bulk API / ADF"]:::accent
    C -->|"per event"| D{"One consumer or<br/>many?"}
    D -->|one| Q["Service Bus queue"]:::accent
    D -->|many| T["Service Bus topic /<br/>Event Grid"]:::accent
```

## 4. Integration principles

1. **API-led layering**: system APIs (one per backend), process APIs (orchestration) and experience APIs (per channel), all published through **API Management**.
2. **Idempotency everywhere**: alternate keys + upsert, message IDs and de-duplication.
3. **Asynchronous by default** for writes that cross system boundaries.
4. **No point-to-point spaghetti**: every interface is registered in the interface catalogue with an owner.
5. **Canonical data model** for core entities (customer, product, order), mapped at the edges.
6. **Observable**: a correlation ID flows from the source through APIM, Service Bus and Functions into Dataverse or F&O and is logged to Application Insights.
7. **Secure**: OAuth 2.0 client credentials or managed identity, private endpoints where possible, and no shared accounts.

## 5. Interface catalogue template

| ID | Name | Source → Target | Style | Trigger | Volume | Latency SLA | Error handling | Owner |
|---|---|---|---|---|---|---|---|---|
| INT-001 | Customer master sync | F&O → Dataverse | Dual-write | Change | 2k/day | < 1 min | Dual-write error log + alert | CRM team |
| INT-002 | Sales order to ERP | Dataverse → F&O | Async (SB + Function → OData) | Order confirmed | 5k/day | < 5 min | DLQ + retry + Teams alert | Integration team |
| INT-003 | Product catalogue | PIM → Dataverse | Batch (Logic App + bulk upsert) | Nightly | 150k | 06:00 | Reconciliation report | Product data team |
| INT-004 | Invoice PDF to customer portal | F&O → Power Pages | Event (business event → Logic App) | Invoice posted | 3k/day | < 15 min | Retry + manual queue | Finance IT |

## 6. Dataverse outbound options compared

| Option | Reliability | Latency | Complexity | Notes |
|---|---|---|---|---|
| Power Automate trigger | Good | Seconds–minutes | Low | Watch the flow run limits per licence |
| Webhook (plug-in step) | Sync or async | Seconds | Medium | The target must be highly available |
| Service Bus service endpoint | High (queued) | Seconds | Medium | Best for enterprise async |
| Event Hubs endpoint | High, streaming | Seconds | Medium | High-volume telemetry |
| Business events (Dataverse) | Catalogue-driven | Seconds | Low–medium | Discoverable in Power Automate and Azure |
| Synapse / Fabric link | Batch / near real time | Minutes | Low | Analytics only |

## 7. Agents as integration consumers

Agents are a new kind of integration client. The design differs because:

- **Tool descriptions are the contract.** A clear OpenAPI summary for each operation drives correct tool selection.
- **Use MCP servers** to expose a curated set of business operations (not raw CRUD) for many agent clients.
- **Guard writes** with confirmation steps and server-side validation (custom APIs or plug-ins).
- **Put APIM in front** for quotas per agent, logging and policy enforcement.

## References

- Dataverse integration: `learn.microsoft.com/power-apps/developer/data-platform/integration-overview`
- Azure Integration Services: `learn.microsoft.com/azure/architecture/reference-architectures/enterprise-integration/basic-enterprise-integration`
- F&O integration overview: `learn.microsoft.com/dynamics365/fin-ops-core/dev-itpro/data-entities/integration-overview`

*Engineer Verduga*
