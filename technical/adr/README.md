# Architecture Decision Records

Decisions that recur across Business Applications engagements, written in the classic ADR format (Status · Context · Decision · Consequences). Copy [adr-template.md](adr-template.md) for new decisions.

| ADR | Title | Status |
|---|---|---|
| [ADR-001](adr-001-copilot-studio-vs-foundry.md) | Copilot Studio as the default agent platform; Foundry for code-first exceptions | Accepted |
| [ADR-002](adr-002-environment-strategy.md) | Zone-based environment strategy with Managed Environments | Accepted |
| [ADR-003](adr-003-dataverse-async-integration.md) | Asynchronous Dataverse integration through Azure Service Bus | Accepted |
| [ADR-004](adr-004-server-side-business-logic.md) | Business rules that must always hold go server-side | Accepted |
| [ADR-005](adr-005-mcp-for-agent-tools.md) | Expose reusable enterprise operations to agents through MCP servers | Accepted |
| [ADR-006](adr-006-managed-identity-integration.md) | Managed identities and certificates instead of client secrets | Accepted |
| [ADR-007](adr-007-pipelines-only-production.md) | Production changes only through pipelines | Accepted |

## ADR template

```markdown
# ADR-NNN · Title

| Field | Value |
|---|---|
| Status | Proposed · Accepted · Superseded by ADR-XXX · Deprecated |
| Date | YYYY-MM-DD |
| Deciders | Names / roles |

## Context
The forces at play: business needs, technical constraints, licensing, risks.

## Options considered
1. Option A: pros and cons.
2. Option B: pros and cons.

## Decision
The option chosen, stated in one or two sentences, then justified.

## Consequences
- Positive:
- Negative / trade-offs:
- Follow-up actions:
```

*Engineer Verduga*
