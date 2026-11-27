# RA-05 · AI-Assisted Lead-to-Cash

> Lead-to-cash across Dynamics 365 Sales and Dynamics 365 Finance. AI agents qualify leads and research opportunities, Copilot supports sellers, and confirmed orders and invoices flow to the ERP through dual-write and business events.

## 1. Process and systems

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    L["Lead<br/>web form · event · email"] --> Q["Qualify<br/>Sales Qualification agent ·<br/>predictive lead scoring"]:::accent
    Q --> O["Opportunity<br/>Sales Research / Opportunity<br/>agents · Copilot"]:::accent
    O --> QT["Quote<br/>price lists · approvals"]
    QT --> SO["Sales order<br/>(Dataverse)"]
    SO -->|dual-write| FSO["Sales order<br/>(D365 Finance)"]
    FSO --> INV["Invoice &amp; posting"]
    INV -->|business event| NOTIF["Notify seller ·<br/>update account timeline"]
```

## 2. Data ownership

| Entity | Master | Sync | Notes |
|---|---|---|---|
| Customer (account) | F&O after credit approval | Dual-write | Prospects exist only in Sales until converted |
| Product / released product | F&O | Dual-write | Read-only in Sales |
| Price list | F&O (trade agreements) or Sales | Dual-write / integration | Pick one master |
| Quote | Sales | — | — |
| Sales order | Sales (creation) → F&O (fulfilment) | Dual-write | Status flows back |
| Invoice | F&O | Dual-write (read-only in Sales) | — |

## 3. AI capabilities by stage

| Stage | Capability | Configuration notes |
|---|---|---|
| Lead | Sales Qualification agent (research-only or research-and-engage modes) | Define qualification criteria, email templates, guardrails, and the hand-off threshold |
| Lead | Predictive lead scoring | Requires history of qualified and disqualified leads; retrain periodically |
| Opportunity | Copilot record summary and "what's new" | Configure summary fields |
| Opportunity | Sales Research agent / research canvas | Natural-language pipeline analysis |
| Opportunity | Conversation intelligence | Call recording via Teams; keywords and competitors |
| Forecast | Premium forecasting | Hierarchy, columns, AI predictions |

## 4. Integration flows

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
sequenceDiagram
    autonumber
    participant S as D365 Sales
    participant DW as Dual-write
    participant F as D365 Finance
    participant EG as Business events → Power Automate
    S->>DW: Sales order created (status: Active)
    DW->>F: Create sales order header + lines
    F-->>DW: Sales order number, status
    DW-->>S: Update order
    F->>F: Pick, pack, invoice
    F->>EG: SalesInvoicePostedBusinessEvent
    EG->>S: Timeline note + seller notification (Teams)
```

## 5. Risks

| Risk | Mitigation |
|---|---|
| Dual-write initial sync conflicts | Clean master data first; set the initial sync direction per map |
| The agent emails prospects with wrong content | Start in research-only mode, review templates, use an approval phase |
| Scoring bias | Exclude demographic attributes, monitor score distribution |

*Engineer Verduga*
