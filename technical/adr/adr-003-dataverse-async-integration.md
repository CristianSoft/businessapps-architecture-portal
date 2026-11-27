# ADR-003 · Asynchronous Dataverse integration through Azure Service Bus

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-04-15 |
| Deciders | Integration architect, CRM lead |

## Context
Changes to orders and accounts in Dataverse must reach the ERP, the WMS and a data platform. Calling these systems synchronously from plug-ins caused timeouts (the 2-minute limit) and coupled user saves to downstream availability.

## Options considered
1. **Synchronous plug-in calls** to each target: tight coupling, poor resilience.
2. **Power Automate per target**: easy, but limited throughput and governance at this volume.
3. **A Service Bus topic registered as a Dataverse service endpoint** (asynchronous plug-in step), with a subscription per consumer processed by Azure Functions.

## Decision
Option 3. Dataverse posts the `RemoteExecutionContext` to a Service Bus topic. Each consumer has its own subscription, dead-letter queue and Function app. Messages carry a correlation ID and are processed idempotently using alternate keys on the target.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    DV["Dataverse<br/>async step on Update"] --> T["Service Bus topic<br/>sbt-dataverse-changes"]:::accent
    T --> S1["sub-erp"] --> F1["Function: ERP sync"]
    T --> S2["sub-wms"] --> F2["Function: WMS sync"]
    T --> S3["sub-lake"] --> F3["Function: lake writer"]
    S1 -.-> D1["DLQ"]
    S2 -.-> D2["DLQ"]
```

## Consequences
- **Positive:** user saves are decoupled; independent scaling and retries per consumer; replay from the DLQ.
- **Negative:** eventual consistency; more Azure components to operate.
- **Follow-up:** alerting on DLQ depth; a runbook for replay. Sample code is in `code/dataverse/ServiceBusConsumer`.

*Engineer Verduga*
