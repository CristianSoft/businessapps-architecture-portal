# 09 · Responsible AI and AI Governance

> **Purpose:** to turn Microsoft's Responsible AI principles into concrete design controls, review gates and operating metrics for AI features and agents in Business Applications.

## 1. Principles to controls

| Principle | What it means in a Business Apps solution | Controls |
|---|---|---|
| **Fairness** | Scoring or routing must not disadvantage groups | Remove protected attributes from features, test outcomes by segment, document model features |
| **Reliability and safety** | AI behaves consistently and fails safely | Evaluation test sets, fallbacks, human handoff, deterministic tools for critical logic |
| **Privacy and security** | Only authorised data is used and exposed | Permission-trimmed grounding, sensitivity labels, DLP, data minimisation |
| **Inclusiveness** | Works for all users | Accessibility (WCAG), multilingual support, plain language |
| **Transparency** | Users know they are talking to AI and why it answered | AI disclaimers, citations, explanations of scores |
| **Accountability** | A human owns every agent and its outcomes | Named owner, RACI, audit trail, incident process |

## 2. AI governance lifecycle

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    I["1 · INTAKE<br/>use case · value ·<br/>risk tier"] --> A["2 · IMPACT<br/>ASSESSMENT"]:::accent
    A --> D["3 · DESIGN<br/>controls ·<br/>human-in-the-loop"]
    D --> E["4 · EVALUATE<br/>quality · safety ·<br/>red teaming"]:::accent
    E --> R["5 · RELEASE<br/>approval gate"]
    R --> M["6 · MONITOR<br/>drift · incidents ·<br/>feedback"]
    M -.-> D
```

## 3. Risk tiering

| Tier | Description | Example | Required controls |
|---|---|---|---|
| **Low** | Internal, read-only, a human always reviews | Meeting recap, email draft | Standard Copilot settings, user training |
| **Medium** | Internal, influences decisions, or writes data with confirmation | Opportunity summary, case triage suggestions | Impact assessment, test set, owner, monitoring |
| **High** | Customer-facing, autonomous, or affects money, rights or safety | Customer service agent, autonomous refunds, credit decisions | Full impact assessment, red teaming, human-in-the-loop, legal review, kill switch, continuous evaluation |

## 4. Human-in-the-loop patterns

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TD
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    AG["Agent proposes action"] --> C{"Risk of action"}
    C -->|low| AUTO["Execute automatically<br/>+ log"]
    C -->|medium| CONF["User confirms<br/>(adaptive card)"]:::accent
    C -->|high| APPR["Approval workflow<br/>(Power Automate approvals /<br/>request for information)"]:::accent
    CONF --> EXE["Execute via deterministic tool"]
    APPR -->|approved| EXE
    APPR -->|rejected| FB["Feedback to agent<br/>+ backlog"]
```

## 5. Evaluation framework

| Dimension | Metric | Method | Target (example) |
|---|---|---|---|
| Groundedness | % of answers supported by the retrieved sources | LLM-as-judge + sampling | ≥ 95 % |
| Relevance | Does it answer the question asked | LLM-as-judge | ≥ 90 % |
| Correctness (facts) | Matches expected answer | Exact / semantic match | ≥ 90 % |
| Tool accuracy | Correct tool and parameters | Test set with expected tool calls | ≥ 95 % |
| Safety | Harmful content, jailbreak resistance | Red-team prompts, Content Safety | 0 critical |
| Experience | CSAT, resolution, escalation rate | Production telemetry | Business-defined |
| Cost | Credits or tokens per resolved session | Telemetry | Within budget |

## 6. AI Center of Excellence

The AI CoE extends the Power Platform CoE with:

- **An AI use-case portfolio**: value versus feasibility versus risk, reviewed monthly.
- **A prompt library**: tested, versioned prompts and instruction templates with owners.
- **Reusable components**: approved MCP servers, connectors, knowledge sources, agent templates.
- **Standards**: agent design canvas, evaluation thresholds per risk tier, naming conventions.
- **Responsible AI board**: approves high-tier use cases, reviews incidents.
- **Enablement**: training paths for makers, developers and business owners.

## 7. Operating AI in production

- **Kill switch**: the ability to disable an agent or a single tool instantly (disable a connection reference or unpublish a channel).
- **Incident process**: classify, contain, notify, root-cause, fix, re-evaluate.
- **Drift watch**: knowledge source changes, model version updates and new release-wave features all trigger re-evaluation.
- **Feedback loop**: thumbs up/down and comments → triage → tuning backlog.

## References

- Microsoft Responsible AI Standard: `microsoft.com/ai/responsible-ai`
- Responsible AI FAQs for Copilot Studio and Dynamics 365: `learn.microsoft.com/microsoft-copilot-studio/responsible-ai-overview`
- Azure AI Content Safety: `learn.microsoft.com/azure/ai-services/content-safety`
- Cloud Adoption Framework, AI governance: `learn.microsoft.com/azure/cloud-adoption-framework/scenarios/ai/govern`

*Engineer Verduga*
