# RA-04 · Agentic Engineering Factory for Dynamics 365 Delivery

> An architecture in which specialised AI agents perform the engineering work of a Dynamics 365 project (requirements, design, build, test, deploy and operate) while certified engineers lead every engagement and approve every change. Each client runs in an isolated tenant.

## 1. Concept

The delivery lifecycle is modelled as a **production line**. Each station is an AI worker with a narrow responsibility. An **orchestrator** plans and routes work, a **human approval gate** sits before anything reaches a client, and a **management layer** of agents improves the factory itself.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    ENG(["Engineer<br/>VS Code workspace"]) -->|assign ticket| ORC["Orchestrator<br/>plans &amp; routes work"]:::accent
    ORC --> P1["Plan<br/>meeting intelligence ·<br/>requirements"]
    P1 --> P2["Design<br/>architecture"]
    P2 --> P3["Build<br/>development ·<br/>code review"]
    P3 --> P4["Test<br/>QA · compliance"]
    P4 --> GATE{"Human<br/>approval gate"}:::accent
    GATE -->|approved| P5["Deploy<br/>DevOps · documentation"]
    P5 --> P6["Operate<br/>monitoring ·<br/>incident analysis"]
    GATE -->|changes requested| ORC
    P5 --> CL["Client tenant<br/>(isolated)"]
```

## 2. Layered architecture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    subgraph MGMT["MANAGEMENT FLOOR · PLATFORM INTELLIGENCE"]
        EVO["Evolution agent<br/>tracks Microsoft releases,<br/>proposes upgrades"]
        AUD["Auditor agent<br/>reviews every run,<br/>flags risks"]
        ECO["Economics agent<br/>AI + cloud spend<br/>vs. delivery"]
    end
    subgraph PROD["PRODUCTION FLOOR · AI WORKERS"]
        ORCH["Orchestrator"]:::accent
        W["11 specialised workers<br/>meeting intelligence → incident analysis"]
        TOOLS["Tool wall<br/>shared skills &amp; MCP tools"]
        MODELS["Frontier models<br/>via Microsoft Foundry"]
    end
    subgraph FND["FOUNDATION · SECURE DATA PLATFORM"]
        HUB["Engagement hub<br/>projects · runs · approvals"]
        VAULT["Client data vault<br/>one per client"]
        MEM["Knowledge &amp; memory"]
        AUDIT["Audit trail"]
    end
    MGMT -.-> PROD
    ORCH --> W
    W --> TOOLS
    W --> MODELS
    PROD --> FND
```

## 3. The AI workers

| Stage | Worker | Input | Output | Tools |
|---|---|---|---|---|
| Plan | Meeting intelligence | Workshop recordings and transcripts | Decisions, actions, open questions | Teams transcripts, Graph |
| Plan | Requirements | Meeting outputs, client documents | User stories with acceptance criteria, fit-gap | Jira / Azure DevOps MCP |
| Design | Architecture | Stories, standards, the ADR log | Solution design, ADRs, data model | Knowledge base, Mermaid |
| Build | Development | Approved design | X++, C# plug-ins, Power Fx, flows, agents | Git, `pac`, build tools |
| Build | Code review | Pull requests | Review comments, quality score | Static analysis, rules |
| Test | QA & testing | Stories + build | Test cases, automated tests, results | Test runners, RSAT / EasyRepro |
| Test | Compliance | Build + client policies | Security, licensing and data residency findings | Policy rules |
| Deploy | DevOps | Approved release | Pipeline runs, deployment records | Azure DevOps / GitHub Actions |
| Deploy | Documentation | Delivered work | Technical and user documentation | Markdown, Word |
| Operate | Monitoring | Telemetry | Health reports, anomaly alerts | App Insights, PPAC |
| Operate | Incident analysis | Incident tickets, logs | Root cause, fix proposal | Logs, knowledge |

## 4. Control principles

1. **Humans approve every change.** No artifact reaches a client environment without an engineer's approval in the workspace.
2. **Client data never mixes.** One isolated tenant and one data vault per client; agents receive a client-scoped context only; no cross-client memory.
3. **The factory improves itself, under governance.** The evolution, auditor and economics agents propose improvements; humans accept them.
4. **Measured economics.** The cost per run (tokens, compute) is tracked against the delivery value of each engagement.

## 5. Security architecture

| Concern | Control |
|---|---|
| Tenant isolation | Separate client tenants; delegated access through GDAP / guest accounts with PIM |
| Agent identity | Each worker has its own identity with least-privilege, client-scoped permissions |
| Secrets | Key Vault per client; no credentials in prompts or memory |
| Data | Client data vault encrypted with per-client keys; retention aligned to contract |
| Audit | Every agent action is logged with run ID, ticket ID, approver and diff |
| Prompt injection | Inputs from client documents are treated as untrusted; tool calls are validated server-side |

## 6. Run lifecycle

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
stateDiagram-v2
    [*] --> Assigned
    Assigned --> Planned: orchestrator builds plan
    Planned --> InProgress: workers execute
    InProgress --> InReview: artifacts ready
    InReview --> Approved: engineer approves
    InReview --> InProgress: changes requested
    Approved --> Deployed: DevOps worker
    Deployed --> Monitored
    Monitored --> [*]
```

## 7. KPIs

| KPI | Definition |
|---|---|
| Lead time per story | Assigned → deployed |
| First-pass approval rate | % of runs approved without changes |
| Defect escape rate | Production defects per release |
| Cost per story point | AI + cloud spend / delivered points |
| Engineer review time | Minutes of human review per run |

*Engineer Verduga*
