# 02 · Solution Architecture Method

> **Purpose:** the repeatable method I use to take a Business Applications engagement from first conversation to stable operation. It combines Microsoft's Success by Design, the Power Platform Well-Architected framework and the Cloud Adoption Framework AI adoption process into one practical delivery flow.

## 1. Lifecycle overview

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    S1["1 · DISCOVER<br/>goals · processes ·<br/>pain points · KPIs"]
    S2["2 · ASSESS<br/>fit-gap · data ·<br/>integration · AI readiness"]
    S3["3 · DESIGN<br/>solution blueprint ·<br/>ADRs · NFRs"]:::accent
    S4["4 · BUILD<br/>iterative sprints ·<br/>ALM · tests"]
    S5["5 · DEPLOY<br/>cutover · hypercare"]
    S6["6 · OPERATE<br/>monitor · tune ·<br/>evolve"]
    S1 --> S2 --> S3 --> S4 --> S5 --> S6
    S6 -.->|feedback & backlog| S2
```

| Phase | Key outputs | Exit criteria |
|---|---|---|
| Discover | Vision statement, business outcomes, KPI baseline, stakeholder map | Sponsor agrees to outcomes and success metrics |
| Assess | Fit-gap matrix, process maps (L1–L3), data and integration inventory, AI use-case portfolio | Every gap is classified as configure, extend or build |
| Design | Solution blueprint, ADRs, environment strategy, security model, integration design, test strategy | Blueprint review passed (see [architecture review checklist](../technical/checklists/architecture-review-checklist.md)) |
| Build | Solutions in source control, pipelines, automated tests, documentation | Definition of Done met per sprint |
| Deploy | Cutover plan, data migration runbook, go-live checklist, hypercare roster | Go/no-go approved |
| Operate | Monitoring dashboards, support model, adoption metrics, AI tuning backlog | KPIs trending to target |

## 2. Discover: from goals to measurable outcomes

I never start with features. I start with **outcomes** and their **measures**:

| Business outcome | KPI | Baseline | Target | AI lever |
|---|---|---|---|---|
| Faster case resolution | Average handle time | 11 min | 8 min | Copilot case summary, knowledge answers |
| More qualified pipeline | Lead-to-opportunity conversion | 9 % | 13 % | Predictive scoring, Sales Qualification agent |
| Lower cost to serve | Self-service containment | 18 % | 40 % | Copilot Studio customer agent |
| Faster month-end close | Days to close | 8 | 5 | Finance agents, reconciliation automation |

Interview techniques I use: **day-in-the-life shadowing**, **process walkthroughs** with real records, and **pain-point voting**, where each stakeholder gets three votes.

## 3. Assess: fit-gap and readiness

### 3.1 Fit-gap classification

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TD
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    R["Requirement"] --> Q1{"Standard feature?"}
    Q1 -->|yes| FIT["FIT<br/>configure"]:::accent
    Q1 -->|no| Q2{"Can the process<br/>adopt the standard?"}
    Q2 -->|yes| ADOPT["ADOPT<br/>change management"]:::accent
    Q2 -->|no| Q3{"Low-code<br/>extension?"}
    Q3 -->|yes| LC["GAP · LOW-CODE<br/>Power Fx · flows · agents"]
    Q3 -->|no| PC["GAP · PRO-CODE<br/>plug-ins · PCF · X++ · Azure"]
```

Each gap is estimated in **T-shirt sizes** and gets an **owner**. Every pro-code gap needs a written justification. In my experience, roughly 30–40 % of "must-have" customisations disappear once the business sees the standard process demonstrated with its own data.

### 3.2 AI readiness assessment

| Dimension | Question | Evidence |
|---|---|---|
| Data | Is the grounding data accurate, current, accessible and permissioned correctly? | Data profiling, SharePoint oversharing report, Dataverse data quality |
| Process | Is the process stable and documented enough for an agent to follow? | Process maps, exception rates |
| People | Are users ready to supervise AI output? | Change readiness survey |
| Platform | Are licences, environments, DLP and Copilot settings in place? | Admin center review |
| Risk | What happens if the AI is wrong? | Impact assessment and human-in-the-loop design |

## 4. Design: the solution blueprint

My solution blueprint document always contains these chapters:

1. **Context and scope**: business outcomes, in/out of scope, assumptions.
2. **Logical architecture**: the C4 context and container views.
3. **Application architecture**: apps, agents, flows, plug-ins and their responsibilities.
4. **Data architecture**: Dataverse model, data ownership, master data, migration, retention.
5. **Integration architecture**: interfaces catalogue with pattern, direction, frequency, volume and error handling.
6. **Security architecture**: identities, business units, roles, teams, field security, Conditional Access.
7. **AI architecture**: agents, knowledge sources, models, guardrails, evaluation plan.
8. **Environment and ALM strategy**: environments, solutions, branching, pipelines.
9. **Non-functional requirements**: performance, availability, scalability, compliance, accessibility.
10. **Decisions**: the ADR log.
11. **Risks and mitigations**.

### C4 context example

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    CUST(["Customer"]) -->|web chat · voice| SYS
    REP(["Service representative"]) -->|Copilot Service workspace| SYS
    SYS["Customer Service Platform<br/>Dynamics 365 Contact Center<br/>+ Copilot Studio agents"]:::accent
    SYS -->|orders, invoices| ERP["ERP<br/>D365 Finance &amp; Operations"]
    SYS -->|identity| ENTRA["Microsoft Entra ID"]
    SYS -->|knowledge| SP["SharePoint knowledge base"]
    SYS -->|analytics| FAB["Microsoft Fabric"]
```

## 5. Build: delivery practices

- **Sprints of two weeks**, with demos on real data from sprint 2 onwards.
- **Definition of Done**: the solution is exported to Git, the pipeline is green, unit tests pass for plug-ins and PCF, agent test sets pass, documentation is updated and an accessibility check is done.
- **Branching:** trunk-based, with short-lived feature branches and a PR review for every change.
- **One solution publisher per customer** and a small number of solutions split by deployment cadence, not by team.

## 6. Deploy: cutover

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
gantt
    title Cutover weekend (illustrative)
    dateFormat  HH:mm
    axisFormat  %H:%M
    section Freeze
    Legacy freeze & final extracts   :a1, 18:00, 2h
    section Deploy
    Managed solutions to PROD        :a2, after a1, 1h
    Configuration data & settings    :a3, after a2, 1h
    section Migrate
    Master data load                 :a4, after a3, 3h
    Open transactions load           :a5, after a4, 3h
    section Validate
    Reconciliation & smoke tests     :a6, after a5, 2h
    Go / no-go                       :milestone, after a6, 0h
```

## 7. Operate: continuous improvement

- **Monitoring**: Application Insights for plug-ins, code apps and Copilot Studio; Power Platform admin center analytics; Copilot Studio analytics (sessions, resolution, escalation, CSAT).
- **AI tuning loop**: review unanswered questions weekly, add or adjust knowledge sources, refine instructions and topics, re-run the evaluation test sets.
- **Release waves**: Microsoft ships two major waves a year (April and October), plus weekly updates. I keep a release-wave impact log per customer and test early-access features in a sandbox.

## 8. Anti-patterns I watch for

| Anti-pattern | Symptom | Remedy |
|---|---|---|
| Lift-and-shift of legacy screens | 200-field forms, no process | Redesign around tasks and business process flows |
| Integration through the UI | Robotic process automation used where an API exists | API-led integration |
| Security added at the end | Everyone is System Administrator in UAT | Security model designed in sprint 0 |
| "Copilot will fix it" | AI on top of bad data | Data readiness first |
| One giant solution | Long deployments, layering conflicts | Segment solutions by cadence and dependency |

## References

- Success by Design: `learn.microsoft.com/dynamics365/guidance/implementation-guide/success-by-design`
- Power Platform Well-Architected: `learn.microsoft.com/power-platform/well-architected`
- Cloud Adoption Framework, AI adoption: `learn.microsoft.com/azure/cloud-adoption-framework/scenarios/ai`

*Engineer Verduga*
