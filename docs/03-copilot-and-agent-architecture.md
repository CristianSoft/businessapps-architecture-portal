# 03 · Copilot and Agent Architecture

> **Purpose:** a decision framework for AI in Business Applications. When do I *configure* embedded Copilot, *extend* Microsoft 365 Copilot, *build* in Copilot Studio, or go *code-first* in Microsoft Foundry? And how do I design agents that are safe, testable and governable?

## 1. The extensibility spectrum

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    A["CONFIGURE<br/>Copilot in Dynamics 365<br/>Copilot in Power Platform<br/>prebuilt agents"]
    B["EXTEND<br/>Microsoft 365 Copilot<br/>declarative agents ·<br/>connectors · actions"]
    C["BUILD LOW-CODE<br/>Copilot Studio<br/>custom agents · topics ·<br/>tools · workflows"]:::accent
    D["BUILD CODE-FIRST<br/>Microsoft Foundry<br/>Agent Service · models ·<br/>Agents SDK"]
    A --> B --> C --> D
```

As you move left to right you gain **control and flexibility**, and you also pay **more in effort, ALM and operational ownership**. I always start from the left and move right only when a requirement forces it.

| Criterion | Configure | Extend M365 Copilot | Copilot Studio | Foundry |
|---|---|---|---|---|
| Time to value | Days | Days–weeks | Weeks | Weeks–months |
| Orchestrator | Microsoft | Microsoft 365 Copilot | Copilot Studio (generative orchestration) | Yours (Agent Service, Semantic Kernel, Agent Framework) |
| Model choice | Fixed | Fixed | Choice of models | Full catalog, fine-tuning, BYO |
| Channels | In-app | M365 apps, Teams | Teams, M365, web, D365, telephony, custom | Any (via API / Agents SDK) |
| Autonomy | Low | Low–medium | Medium–high (triggers, autonomous agents) | High |
| Licensing | D365 / Power Platform | M365 Copilot licence | Copilot Credits | Azure consumption |
| Who builds | Functional consultant | Maker / developer | Maker / developer | Developer / data scientist |

## 2. Decision tree

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TD
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    Q0{"Does a prebuilt Copilot feature<br/>or agent already solve it?"} -->|yes| R0["Configure it"]:::accent
    Q0 -->|no| Q1{"Users are employees working<br/>inside Microsoft 365, and the<br/>task is grounded in their data?"}
    Q1 -->|yes| Q2{"Need custom orchestration,<br/>external channels or autonomy?"}
    Q2 -->|no| R1["Declarative agent for<br/>Microsoft 365 Copilot"]:::accent
    Q2 -->|yes| R2["Copilot Studio custom agent"]:::accent
    Q1 -->|no| Q3{"Customers or external channels,<br/>business process, connectors?"}
    Q3 -->|yes| R2
    Q3 -->|no| Q4{"Custom models, fine-tuning,<br/>complex multi-step reasoning,<br/>strict latency or data processing?"}
    Q4 -->|yes| R3["Foundry agent<br/>(optionally connected to Copilot Studio)"]:::accent
    Q4 -->|no| R2
```

## 3. Anatomy of an agent

Every agent, whatever the platform, has the same six building blocks. I document each one in the design.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    TRG["Triggers<br/>user message · event ·<br/>schedule"] --> ORC
    ORC["Orchestrator + model<br/>plans, selects tools,<br/>reasons"]:::accent
    INS["Instructions<br/>role · tone · rules ·<br/>boundaries"] --> ORC
    KNW["Knowledge<br/>SharePoint · Dataverse ·<br/>websites · files · Graph"] --> ORC
    ORC --> TLS["Tools / actions<br/>connectors · flows · MCP ·<br/>REST · computer use"]
    ORC --> OUT["Output<br/>answer · adaptive card ·<br/>record update · handoff"]
    MEM["Memory &amp; state<br/>variables · conversation ·<br/>user context"] <--> ORC
```

| Block | Design questions |
|---|---|
| Triggers | Who or what starts the agent? Conversational, event-driven (Dataverse row change, email), or scheduled? |
| Instructions | What is the agent's role? What must it never do? When must it escalate? |
| Knowledge | Which sources, with what permissions? How fresh? Who owns their quality? |
| Tools | Which systems can it read and write? With whose identity: the user's (delegated) or the agent's own? |
| Memory | What state must persist across turns and sessions? What must *not* be stored? |
| Output | Free text, structured cards, record changes, handoff to a human? |

## 4. Agent types

| Type | Behaviour | Example | Key control |
|---|---|---|---|
| **Prompt-and-response (retrieval) agent** | Answers questions from knowledge | HR policy agent | Grounding quality, citations |
| **Task agent** | Executes a defined task when asked | "Create a return order" | Tool permissions, confirmation step |
| **Autonomous agent** | Acts on triggers without a user prompt, plans multiple steps | Lead qualification from inbound email | Human-in-the-loop, audit, scope limits |
| **Multi-agent (orchestrator + specialists)** | A parent agent routes to child or connected agents | Service orchestrator → billing agent, returns agent | Clear routing descriptions, no overlap |

## 5. Orchestration patterns

### 5.1 Generative orchestration in Copilot Studio

With generative orchestration, the model chooses topics, tools, knowledge and connected agents **from their names and descriptions**. The quality of those descriptions *is* the routing logic, so I treat them as code: they are reviewed, versioned and tested.

### 5.2 Multi-agent design

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    U(["User / event"]) --> O["Orchestrator agent<br/>Copilot Studio"]:::accent
    O -->|child agent| A1["Order status agent<br/>(inline, same solution)"]
    O -->|connected agent| A2["Returns agent<br/>(separate Copilot Studio agent)"]
    O -->|A2A / Foundry| A3["Pricing optimisation agent<br/>(Foundry, custom model)"]
    O -->|MCP| M["ERP MCP server<br/>(tools: getOrder, createReturn)"]
    A1 --> DV[("Dataverse")]
    A2 --> FO[("D365 F&amp;O")]
```

Rules I apply to multi-agent designs:

1. **One responsibility per agent**, described in a single sentence.
2. **Child agents** when the components share a lifecycle. **Connected agents** when they are owned and released independently.
3. **Use MCP** to expose a reusable *set of tools* from a system. **Use A2A** to delegate to another *agent* that reasons for itself.
4. **Pass context explicitly** (customer ID, locale, auth context) rather than hoping the model infers it.
5. **Test routing** with a dedicated test set: one utterance per intent plus ambiguous and adversarial cases.

## 6. Grounding and knowledge design

| Source | Strengths | Watch out for |
|---|---|---|
| SharePoint / OneDrive | Rich documents, respects user permissions | Oversharing. Run SharePoint Advanced Management reports first. |
| Dataverse | Structured business data, security model respected | Choose tables and columns deliberately; add synonyms and glossary |
| Public websites | Product information, FAQs | Freshness, and the brand risk of third-party content |
| Copilot connectors (Graph) | Bring external content (ServiceNow, Confluence, SQL) into the semantic index | ACL mapping, crawl schedules |
| Azure AI Search / Foundry IQ | Custom chunking, vector + hybrid search, large corpora | Ownership of the indexing pipeline |
| Fabric data agents | Natural-language questions over analytical data | Semantic model quality |

**The RAG quality chain:** clean source → right chunking → right retrieval (hybrid + semantic ranking) → grounded prompt → citations → evaluation. A weak link anywhere produces confident but wrong answers.

## 7. Tooling: how agents act

- **Power Platform connectors** (1,500+) and **custom connectors** (OpenAPI) for standard systems.
- **Agent flows / workflows** for deterministic, multi-step logic with error handling and human approvals.
- **MCP servers** for reusable, discoverable tool catalogues that work across Copilot Studio, Foundry, GitHub Copilot and other MCP clients.
- **REST API tools** for direct API calls with OpenAPI descriptions.
- **Computer use** when no API exists: the agent operates a website or desktop app through the UI. This is the last resort, and it needs strong guardrails.
- **Prompts (AI Builder / prompt tool)** for reusable, parameterised LLM calls with structured output.

> **Deterministic versus non-deterministic.** Anything that must happen the same way every time, such as calculating a price, posting a journal or applying a policy, belongs in a deterministic tool (a flow, a plug-in or an API). The model decides *when* to call it, never *how* the calculation works.

## 8. Identity and authentication for agents

| Scenario | Authentication | Note |
|---|---|---|
| Employee in Teams / M365 Copilot | Entra ID SSO, delegated user tokens | The agent sees only what the user can see |
| Customer on a website | No auth, or authenticated via an identity provider (Entra External ID, OAuth) | Never expose internal data without auth |
| Autonomous agent | Agent identity (Microsoft Entra Agent ID) or app registration / managed identity, with maker-provided credentials scoped by least privilege | Audit every action; restrict scope |
| Tools calling APIs | OAuth 2.0 via connectors; APIM in front of internal APIs | No secrets in agent configuration; use Key Vault-backed connections |

## 9. Evaluation and testing

1. **Test sets**: curated utterances with expected outcomes, covering happy path, edge cases, off-topic and jailbreak attempts.
2. **Evaluation methods**: exact or semantic match for facts, LLM-as-judge for groundedness, relevance and completeness, and tool-call correctness for task agents.
3. **Regression on every change**: instructions, knowledge, model or tool changes all trigger the test set in the pipeline.
4. **Production telemetry**: resolution rate, escalation rate, abandonment, CSAT, latency, cost per conversation.

## 10. Reference: agent design canvas

I fill this one-page canvas for every agent before building it:

| Field | Content |
|---|---|
| Name and one-sentence purpose | |
| Users and channels | |
| Business KPI and target | |
| Agent type (retrieval / task / autonomous / orchestrator) | |
| Knowledge sources and owners | |
| Tools and the identity each uses | |
| Escalation and human-in-the-loop points | |
| Prohibited actions and content | |
| Data classification and residency | |
| Evaluation set and pass criteria | |
| Cost model (credits or tokens per session × volume) | |
| Owner and support model | |

A template version is in [technical/implementation-guides/agent-design-canvas.md](../technical/implementation-guides/agent-design-canvas.md).

## References

- Microsoft 365 Copilot extensibility overview: `learn.microsoft.com/microsoft-365-copilot/extensibility`
- Copilot Studio: generative orchestration, multi-agent, MCP: `learn.microsoft.com/microsoft-copilot-studio`
- Foundry Agent Service: `learn.microsoft.com/azure/ai-foundry/agents`
- Model Context Protocol: `modelcontextprotocol.io`

*Engineer Verduga*
