# RA-01 · AI-First Customer Service

> A contact center in which a Copilot Studio customer agent resolves routine requests on voice and digital channels, a unified routing engine hands complex cases to the best human representative, and Copilot assists that representative with summaries, knowledge and next steps.

## 1. Context

| Item | Value |
|---|---|
| Industry | Retail / utilities / financial services (pattern is industry-agnostic) |
| Volume | 50k conversations per month across voice, chat and WhatsApp |
| Goals | 40 % self-service containment, −25 % average handle time, CSAT ≥ 4.3 |
| Constraints | PII and payment data, multilingual (EN/ES), 24/7 |

## 2. Logical architecture

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    C(["Customer"]) --> CH["Channels<br/>voice · chat widget ·<br/>WhatsApp · SMS"]
    CH --> UR["Unified routing<br/>classification · intent ·<br/>skills · queues"]
    UR --> CA["Customer agent<br/>Copilot Studio<br/>(voice + digital)"]:::accent
    CA -->|resolved| END(["Done + survey"])
    CA -->|escalate with context| UR2["Route to representative"]
    UR2 --> REP["Copilot Service workspace<br/>+ Copilot (summaries · Ask a question ·<br/>drafts)"]:::accent
    CA --> TOOLS["Tools<br/>order lookup · returns ·<br/>billing (MCP / connectors)"]
    REP --> DV[("Dataverse<br/>cases · conversations ·<br/>knowledge")]
    CA --> KB["Knowledge<br/>D365 knowledge articles ·<br/>SharePoint · website"]
    TOOLS --> ERP["ERP / billing APIs<br/>via APIM"]
    DV --> AN["Analytics<br/>Power BI · Fabric ·<br/>Quality Evaluation agent"]
```

## 3. Components

| Layer | Component | Responsibility |
|---|---|---|
| Channels | D365 Contact Center voice (Azure Communication Services), chat widget, WhatsApp, SMS | Customer entry points |
| Routing | Unified routing: workstreams, classification rules, intent-based and skills-based routing, queues with overflow | Get the conversation to the right agent or person |
| Self-service | Copilot Studio customer agent with generative orchestration, voice (IVR) configuration, DTMF fallback | Resolve routine intents end to end |
| Assist | Copilot in Customer Service: conversation and case summaries, Ask a question, email drafts, knowledge search | Reduce handle time |
| Knowledge | Knowledge articles in Dataverse, Customer Knowledge Management agent, SharePoint | Single source of truth |
| Integration | MCP server / custom connectors via APIM to order, billing and logistics systems | Let agents act |
| Quality | Quality Evaluation agent, supervisor dashboards, Copilot analytics | Continuous improvement |
| Data | Dataverse + Fabric link | Operational and analytical data |

## 4. Key flows

### 4.1 Self-service with escalation

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
sequenceDiagram
    autonumber
    actor Cu as Customer
    participant CA as Customer agent (Copilot Studio)
    participant T as Order tool (APIM → ERP)
    participant UR as Unified routing
    participant R as Representative + Copilot
    Cu->>CA: "Where is my order 4471?"
    CA->>CA: Authenticate (OTP / signed-in)
    CA->>T: getOrderStatus(4471)
    T-->>CA: Shipped · ETA tomorrow
    CA-->>Cu: Status + tracking link
    Cu->>CA: "The last one arrived damaged, I want a refund"
    CA->>CA: Policy: refunds over $200 need a human
    CA->>UR: Escalate (intent=refund, orderId, sentiment, transcript)
    UR->>R: Route to "Returns · ES · Tier 2" queue
    R->>R: Copilot summary of the bot conversation
    R-->>Cu: Resolves refund
```

### 4.2 Context handoff contract

| Variable | Source | Used by |
|---|---|---|
| `msdyn_CustomerId` | Authentication step | Routing + customer identification on the representative's screen |
| `Intent` | Agent classification | Intent-based routing |
| `Language` | Detected locale | Language skill |
| `Sentiment` | Agent analysis | Priority |
| `OrderId` | Conversation | Representative session template |

## 5. Non-functional requirements

| NFR | Target | Design response |
|---|---|---|
| Availability | 99.9 % | Microsoft SLA; fallback queue when the agent is unavailable |
| Latency (voice) | < 1.5 s per turn | Voice-optimised instructions, lightweight tools, response caching |
| Security | PCI DSS scope reduction | Payment through a secure IVR / pay-by-link, sensitive data masking, no card data in transcripts |
| Privacy | GDPR / local law | Transcript retention policy, data subject request process |
| Scale | Peaks 3× | Capacity profiles, overflow to callback |

## 6. Risks and mitigations

| Risk | Mitigation |
|---|---|
| The agent gives an incorrect policy answer | Knowledge ownership, evaluation test sets, citations, a weekly unanswered-questions review |
| Escalation loops | Max-turn rules, explicit "talk to a person" topic |
| Credit cost overrun | Cost per conversation monitored, capacity alerts, containment targets per intent |
| Representatives distrust Copilot | Training, feedback buttons, measured impact on AHT |

## 7. Implementation path

1. **Foundation (4 weeks):** Contact Center provisioning, channels, unified routing, queues, representative experience.
2. **Assist (4 weeks):** Copilot summaries, Ask a question, knowledge base clean-up.
3. **Self-service (6 weeks):** top 10 intents in the customer agent, tools via APIM, escalation handoff.
4. **Optimise (continuous):** quality evaluation, intent expansion, voice tuning.

*Engineer Verduga*
