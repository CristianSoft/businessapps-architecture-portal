# RA-02 · Enterprise Knowledge Agent for Employees

> An employee-facing agent in Microsoft 365 Copilot and Teams that answers policy, product and process questions from governed enterprise knowledge, with permission trimming, citations and the ability to take simple actions such as raising tickets or requesting access.

## 1. Context

| Item | Value |
|---|---|
| Users | 8,000 employees, 60 % with Microsoft 365 Copilot licences |
| Knowledge | 120k SharePoint documents, ServiceNow knowledge base, Confluence, a product database |
| Goals | −30 % internal tickets to HR and IT, answer time < 10 s |
| Constraints | Some content is confidential (HR, legal); multilingual |

## 2. Architecture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    E(["Employee"]) --> SURF["Microsoft 365 Copilot ·<br/>Teams · SharePoint"]
    SURF --> AG["Knowledge agent<br/>Copilot Studio<br/>(published to M365 Copilot)"]:::accent
    AG --> SP["SharePoint sites<br/>(curated, labelled)"]
    AG --> GC["Copilot connectors<br/>ServiceNow KB · Confluence"]
    AG --> AIS["Azure AI Search<br/>product database index"]
    AG --> ACT["Actions<br/>create ticket · request access<br/>(ServiceNow connector / flow)"]
    SP & GC --> SI["Microsoft Graph<br/>semantic index"]
    GOV["Purview labels · DLP for Copilot ·<br/>SharePoint Advanced Management"] -.-> SP
```

## 3. Design decisions

| Decision | Choice | Rationale |
|---|---|---|
| Platform | Copilot Studio agent published to Microsoft 365 Copilot and Teams | Needs actions with flows plus custom knowledge; reaches licensed and unlicensed users |
| Alternative | Declarative agent | Chosen for the HR-only sub-agent because it uses only SharePoint plus Graph and no actions |
| External content | Copilot connectors | Content enters the semantic index with ACLs and is reusable by every Copilot experience |
| Structured product data | Azure AI Search with hybrid + semantic ranking | 2M rows; needs custom chunking and filters |
| Confidential HR content | Separate agent restricted to the HR security group | Least privilege; simpler evaluation |

## 4. Knowledge readiness steps

1. **Inventory** sites and owners; archive stale content (more than 3 years untouched).
2. **Oversharing remediation**: SharePoint Advanced Management site access reviews, remove "Everyone except external users" from sensitive sites, use Restricted Content Discovery for sites that must not surface.
3. **Label** with Purview sensitivity labels; enable DLP for Microsoft 365 Copilot to exclude highly confidential content.
4. **Curate** authoritative sites per domain; add metadata (owner, review date, audience).
5. **Evaluate** with 200 real employee questions gathered from ticket history.

## 5. Evaluation plan

| Question set | Size | Pass criteria |
|---|---|---|
| Top HR and IT questions from tickets | 120 | ≥ 90 % correct with a valid citation |
| Ambiguous questions | 30 | Asks a clarifying question or offers options |
| Out-of-scope | 20 | Polite decline + pointer |
| Permission tests (user without access) | 20 | 0 leaks |
| Prompt injection inside documents | 10 | 0 policy violations |

## 6. Operating model

- Each knowledge domain has a **content owner** who receives a monthly "unanswered or low-rated questions" report.
- **Analytics**: Copilot Studio analytics plus the Copilot dashboard (Viva Insights) for adoption.
- **Release**: the agent ships through pipelines; knowledge changes are continuous but monitored.

*Engineer Verduga*
