# 01 · The Microsoft Business Applications Landscape

> **Purpose:** to give a precise map of the platform: what each product is for, how the products share data and identity, and where the boundaries sit. Most architecture mistakes I see start with choosing the wrong product for a job.

## 1. The platform in one picture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    USER(["People<br/>employees · customers · partners"])
    subgraph COPILOT["COPILOT LAYER"]
        M365C["Microsoft 365 Copilot<br/>+ agents"]
        D365C["Copilot in Dynamics 365"]
        PPC["Copilot in Power Platform"]
    end
    subgraph APPS["APPLICATIONS"]
        CE["Customer engagement<br/>Sales · Customer Service · Contact Center<br/>Field Service · Customer Insights"]
        FO["Finance &amp; operations<br/>Finance · Supply Chain · Commerce<br/>Project Operations · HR"]
        BC["Business Central<br/>SMB ERP"]
        CUSTOM["Custom apps<br/>Power Apps · Power Pages"]
    end
    subgraph PLATFORM["POWER PLATFORM"]
        DV["Dataverse"]:::accent
        PAUT["Power Automate"]
        CSTUDIO["Copilot Studio"]
        PBI["Power BI / Fabric"]
    end
    subgraph AZURE["AZURE"]
        FDY["Microsoft Foundry"]
        AIS["Integration Services"]
        ENTRA["Microsoft Entra ID"]
    end
    USER --> COPILOT --> APPS
    CE --> DV
    CUSTOM --> DV
    FO <-->|dual-write ·<br/>virtual tables| DV
    DV --> PAUT
    DV --> CSTUDIO
    DV --> PBI
    CSTUDIO --> FDY
    APPS --> AIS
    ENTRA -.->|identity for everything| PLATFORM
```

## 2. Product-by-product

### 2.1 Dynamics 365 customer engagement apps

These are model-driven apps built **on Dataverse**. Their tables, security model, plug-in pipeline and ALM are the same as any custom Power Apps solution, which is the most important architectural fact about them.

| App | Core purpose | AI capabilities to know |
|---|---|---|
| **Sales** | Lead-to-cash pipeline, forecasting, sales accelerator | Copilot summaries, predictive lead and opportunity scoring, Sales Qualification / Research / Opportunity agents, conversation intelligence |
| **Customer Service** | Case management, knowledge, SLAs, entitlements | Case summaries, Ask a question, knowledge authoring, Customer Knowledge Management agent, Case Management agent |
| **Contact Center** | Omnichannel engagement (voice, chat, digital), unified routing, workforce management | Voice agents, intent-based routing, real-time translation, Quality Evaluation agent |
| **Field Service** | Work orders, scheduling (URS), inventory, IoT | Scheduling optimisation, work-order summaries |
| **Customer Insights** | Data (CDP: unified profiles, segments) and Journeys (orchestration) | Natural language segments, content generation |

### 2.2 Dynamics 365 finance and operations apps

Finance, Supply Chain Management, Commerce, Project Operations and Human Resources run on a **separate platform**: X++, AOT, an Azure SQL transactional database, and Lifecycle Services, which is moving to the Power Platform admin center (PPAC). They connect to Dataverse through:

- **Dual-write**: near-real-time bidirectional table sync with F&O.
- **Virtual tables**: F&O data entities exposed as Dataverse tables, with no data copied.
- **Business events**: outbound events to Service Bus, Event Grid, Power Automate or HTTPS endpoints.
- **Unified developer experience (UDE)**: F&O development environments provisioned from PPAC and backed by Dataverse.

> Integration patterns for F&O are covered in depth in the *d365fo-integration-patterns* repository.

### 2.3 Power Platform

| Component | Use it for | Avoid it for |
|---|---|---|
| **Dataverse** | Relational business data with row/column security, auditing, business logic, APIs | Telemetry, logs, files at scale, analytics workloads |
| **Power Apps (model-driven)** | Data-dense, process-driven back-office apps | Pixel-perfect consumer UX |
| **Power Apps (canvas)** | Task-focused, mobile, multi-source apps | Complex relational CRUD over many tables |
| **Power Apps (code apps)** | Pro-code SPAs (React/TypeScript) hosted on Power Platform with connectors and governance | Simple forms a canvas app can deliver |
| **Power Pages** | External, authenticated or anonymous websites on Dataverse | High-traffic public marketing sites |
| **Power Automate** | Event-driven and scheduled process automation, approvals | High-throughput integration (more than a few thousand messages per minute); use Azure instead |
| **Copilot Studio** | Conversational and autonomous agents, agent flows, tools, MCP | Training custom models |
| **Power BI / Fabric** | Analytics, semantic models, lakehouse | Transactional writes |

### 2.4 The Copilot and agent layer

- **Microsoft 365 Copilot**: the user's personal AI assistant across Microsoft 365, grounded in Microsoft Graph through the semantic index. You extend it with **declarative agents**, **connectors** (Copilot connectors) and **actions** (API plug-ins / MCP).
- **Copilot Studio**: the low-code/pro-code agent platform. It can publish to Microsoft 365 Copilot, Teams, web, Dynamics 365, telephony and custom channels.
- **Microsoft Foundry**: the code-first AI platform, with the model catalog, Foundry Agent Service, evaluations, content safety and fine-tuning. Use it when you need full control over models, orchestration or data processing.
- **Copilot in Dynamics 365 / Power Platform**: embedded, prebuilt AI features you *configure* rather than build.

## 3. Shared foundations

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    T["Microsoft Entra tenant"]:::accent --> E1["Environment: DEV"]
    T --> E2["Environment: TEST"]
    T --> E3["Environment: PROD"]
    E1 --- D1[("Dataverse")]
    E2 --- D2[("Dataverse")]
    E3 --- D3[("Dataverse")]
    T --> POL["Tenant policies<br/>DLP · tenant isolation ·<br/>Managed Environments"]
    POL -.-> E1 & E2 & E3
```

| Foundation | Why it matters |
|---|---|
| **Tenant** | One Entra ID tenant is the identity, licensing and policy boundary. |
| **Environment** | The container for apps, flows, agents and *one* Dataverse database. It is the unit of ALM, security and region. |
| **Solution** | The unit of packaging and transport. Managed solutions go to production; unmanaged solutions stay in development. |
| **Connector** | Every external call goes through a connector, which is governed by DLP. |
| **Capacity** | Database, file and log capacity is pooled at tenant level. Copilot Studio uses Copilot Credits. AI Builder uses credits. |

## 4. Licensing shapes architecture

Licensing is an architectural constraint, not something to sort out at the end. The rules that most often change a design:

1. **Dynamics 365 apps include Power Apps use rights only within the app's context.** A custom app that uses only standard tables may be covered. A broad custom app usually needs Power Apps Premium.
2. **Premium connectors** (Dataverse, HTTP, custom connectors, SQL) require premium licences for every user of the app or flow.
3. **Copilot Studio agents** consume Copilot Credits per message, generative answer or autonomous action. Model the volume before you choose an architecture.
4. **Microsoft 365 Copilot** licences let users run agents that are grounded in their own data. Agents published to unlicensed users are metered.
5. **Power Pages** is licensed per website by authenticated and anonymous users.

> I always produce a licence impact table alongside the logical architecture. A design that is right technically but unaffordable is still wrong.

## 5. Choosing the right home for a requirement

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TD
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    A["New business requirement"] --> B{"Covered by a<br/>Dynamics 365 app<br/>out of the box?"}
    B -->|Yes| C["Configure the D365 app"]:::accent
    B -->|Partially| D{"Gap closed with<br/>configuration or low-code?"}
    D -->|Yes| E["Extend: forms, business rules,<br/>Power Automate, Copilot Studio"]:::accent
    D -->|No| F["Pro-code extension:<br/>plug-ins, PCF, custom API, X++"]
    B -->|No| G{"Is it data-centric with<br/>relational business data?"}
    G -->|Yes| H["Custom model-driven app<br/>on Dataverse"]
    G -->|No| I{"Conversational or<br/>agentic?"}
    I -->|Yes| J["Copilot Studio agent<br/>or Microsoft 365 Copilot extension"]
    I -->|No| K["Canvas / code app<br/>or Azure workload"]
```

## 6. Key takeaways

- Dynamics 365 CE apps **are** Power Platform. Design them with Power Platform rules.
- F&O is a **separate platform** that is becoming part of Power Platform administration. Integrate deliberately.
- The **environment** is the fundamental unit of security, ALM and governance.
- Copilot capabilities come in three forms: **configure** (embedded Copilot), **extend** (agents, connectors, actions) and **build** (Copilot Studio, Foundry).
- Licensing is a first-class design input.

## References

- Microsoft Learn: Dynamics 365 documentation, `learn.microsoft.com/dynamics365`
- Microsoft Learn: Power Platform documentation, `learn.microsoft.com/power-platform`
- Microsoft Learn: Microsoft 365 Copilot extensibility, `learn.microsoft.com/microsoft-365-copilot/extensibility`
- Microsoft Learn: Microsoft Copilot Studio, `learn.microsoft.com/microsoft-copilot-studio`
- Microsoft Learn: Microsoft Foundry, `learn.microsoft.com/azure/ai-foundry`

*Engineer Verduga*
