# ADR-001 · Copilot Studio as the default agent platform; Foundry for code-first exceptions

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-03-10 |
| Deciders | Solution architect, AI lead, platform owner |

## Context
Business units are asking for agents in customer service, HR, sales and finance. Without a default, teams pick tools ad hoc, which fragments ALM, governance and skills. Microsoft offers two primary build platforms: **Copilot Studio** (low-code with pro-code extensibility, governed by Power Platform) and **Microsoft Foundry** (code-first, full model and orchestration control, governed by Azure).

## Options considered
1. **Copilot Studio for everything.** Fast, governed, integrates with D365 and M365. Limited for custom models and complex reasoning pipelines.
2. **Foundry for everything.** Maximum control. Higher engineering cost, and channels plus business-user maintenance must be built.
3. **Copilot Studio by default, Foundry for exceptions, connected through multi-agent patterns.**

## Decision
Option 3. Copilot Studio is the default platform for business agents. Foundry is used when at least one of these applies:

- custom or fine-tuned models are required;
- a complex multi-step reasoning or data-processing pipeline is needed;
- strict latency or throughput needs exceed Copilot Studio's;
- the agent is a pure backend service with no conversational channel.

Foundry agents are exposed to users **through** Copilot Studio (connected agent / A2A) or Microsoft 365 Copilot when a conversational surface is needed.

## Consequences
- **Positive:** one governance model for most agents; makers can maintain topics and knowledge; reuse of 1,500+ connectors.
- **Negative:** two ALM toolchains (solutions versus Azure DevOps / IaC) for the exceptions.
- **Follow-up:** publish the Foundry exception criteria in the AI CoE intake form; create a connected-agent template.

*Engineer Verduga*
