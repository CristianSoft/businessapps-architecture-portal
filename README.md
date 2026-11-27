# businessapps-architecture-portal

**Architecture and documentation portal for Microsoft Business Applications, Copilot, Power Platform, and enterprise integrations.**

Author: **Engineer Verduga**, Microsoft Business Applications & AI Solution Architect

---

This portal is my working body of knowledge for designing, governing, and delivering solutions on **Dynamics 365, Power Platform, Dataverse, Microsoft 365 Copilot, Copilot Studio, and Microsoft Foundry**. It combines architecture articles, reference architectures, implementation guides, governance models, decision records, and deployable code. Everything here is written to be reused on real engagements: each page states the problem, the options, the decision, and the trade-offs.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    D["docs/<br/>Architecture articles<br/><i>why and what</i>"]:::accent
    T["technical/<br/>Reference architectures,<br/>ADRs, guides, checklists<br/><i>how, precisely</i>"]
    C["code/<br/>ALM pipelines, agents,<br/>plug-ins, governance scripts<br/><i>proof it works</i>"]
    P["pdf/<br/>Consolidated edition<br/><i>to share offline</i>"]
    D --> T --> C
    D -.-> P
    T -.-> P
```

## Portal map

| Section | What you will find | Start with |
|---|---|---|
| [docs/](docs/) | Architecture articles: platform landscape, solution architecture method, Copilot & agent architecture, governance, Dataverse, integration, security, ALM, responsible AI | [docs/README.md](docs/README.md) |
| [technical/reference-architectures/](technical/reference-architectures/) | End-to-end reference architectures with diagrams, component lists, NFRs and risks | [RA-01](technical/reference-architectures/ra-01-ai-customer-service-agent.md) |
| [technical/adr/](technical/adr/) | Architecture Decision Records for recurring Business Apps decisions | [ADR index](technical/adr/README.md) |
| [technical/implementation-guides/](technical/implementation-guides/) | Step-by-step guides: environment strategy, Copilot Studio ALM, Dataverse security, Copilot readiness | [Guides index](technical/implementation-guides/README.md) |
| [technical/checklists/](technical/checklists/) | Architecture review, go-live and AI readiness checklists | [Checklists](technical/checklists/README.md) |
| [code/](code/) | Deployable artifacts: pipelines, declarative agents, Dataverse plug-ins, PCF, governance scripts, Bicep | [code/README.md](code/README.md) |
| [pdf/](pdf/) | The latest consolidated PDF edition of the whole portal | [businessapps-architecture-portal.pdf](pdf/businessapps-architecture-portal.pdf) |

## Architecture principles I apply

1. **Configure before you extend, extend before you build.** Use out-of-the-box capability first, low-code extensions second, pro-code last, and record the reason for each step up.
2. **Dataverse is the system of engagement, not a dumping ground.** Model the business, not the integration payloads.
3. **Agents are applications.** They get requirements, identity, ALM, tests, telemetry and an owner, like any other workload.
4. **Governance is a product.** Environment strategy, DLP, Managed Environments and the CoE are designed up front, not patched later.
5. **Security and identity first.** Least privilege, managed identities, no secrets in code, Conditional Access for people *and* agents.
6. **Everything as code.** Solutions, pipelines, environment settings and infrastructure live in source control.
7. **Measure value.** Every AI feature has a baseline, a KPI and a cost model before it ships.

## Platform landscape covered

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    subgraph EXP["EXPERIENCE"]
        M365["Microsoft 365 Copilot<br/>Teams · Outlook · SharePoint"]
        APPS["Dynamics 365 apps<br/>Sales · Service · Contact Center<br/>Finance · Supply Chain"]
        PA["Power Apps<br/>canvas · model-driven · code apps · Power Pages"]
    end
    subgraph AI["AI &amp; AGENTS"]
        CS["Copilot Studio<br/>agents · topics · tools · workflows"]:::accent
        FDY["Microsoft Foundry<br/>models · agent service · evaluations"]:::accent
    end
    subgraph DATA["DATA &amp; LOGIC"]
        DV["Dataverse<br/>tables · security · plug-ins · events"]
        PAU["Power Automate<br/>cloud flows · desktop flows"]
        FAB["Microsoft Fabric<br/>OneLake · lakehouse · Power BI"]
    end
    subgraph INT["INTEGRATION &amp; PLATFORM"]
        AIS["Azure Integration Services<br/>APIM · Logic Apps · Service Bus · Event Grid · Functions"]
        ID["Microsoft Entra ID<br/>identities · Conditional Access · Agent ID"]
        GOV["Governance<br/>Managed Environments · DLP · Purview · CoE"]
    end
    EXP --> AI --> DATA --> INT
```

## How to read a page

Every architecture article follows the same order: **Context → Problem → Options → Recommendation → Trade-offs → Implementation notes → References**. Reference architectures add **Components, Flows, Non-functional requirements and Risks**. ADRs follow the classic **Status / Context / Decision / Consequences** format.

## Building the PDF edition

```bash
cd tools/pdf
npm install
node build-pdf.cjs pdf.config.json
```

The script renders every Markdown page, including the Mermaid diagrams, into `pdf/businessapps-architecture-portal.pdf` with a cover page and table of contents. See [tools/pdf/README.md](tools/pdf/README.md).

## Related repositories

- **d365fo-integration-patterns**: integration patterns and reference architectures for Dynamics 365 Finance & Operations.
- **enterprise-architecture-patterns**: a vendor-neutral pattern catalog grounded in Azure, Dynamics 365 and Power Platform.
- **copilot-businessapps-lab**: practical Copilot and agent experiments for Business Applications.
- **microsoft-certification-notes**: study guides for the Microsoft AI Business Solutions certifications.

---

© Engineer Verduga. Content reflects Microsoft documentation and product capabilities as of November 2026. Product names and features change frequently. Validate against Microsoft Learn before you make a production decision.
