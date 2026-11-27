# ADR-005 · Expose reusable enterprise operations to agents through MCP servers

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-06-05 |
| Deciders | AI lead, integration architect, security architect |

## Context
Several agents (customer service, sales, internal IT) need the same ERP operations: order status, returns, invoice copies. Each team was building its own custom connector with different descriptions and permissions. Agent clients now include Copilot Studio, Foundry agents and developer tools such as GitHub Copilot.

## Options considered
1. **A custom connector per agent**: duplicated effort, inconsistent tool descriptions.
2. **One shared custom connector**: reusable, but only inside Power Platform.
3. **One MCP server per business domain**, behind API Management, consumable by any MCP-capable client.

## Decision
Option 3. Domain MCP servers (orders, billing, logistics) expose curated, business-level tools, not raw CRUD, with descriptions reviewed by the AI CoE. APIM provides OAuth authentication, per-agent quotas and logging. Copilot Studio consumes the servers through its MCP tool onboarding.

## Consequences
- **Positive:** one contract across agent platforms; consistent tool selection; centralised security.
- **Negative:** a new component type to build and operate; the MCP specification is still evolving.
- **Follow-up:** tool description style guide; contract tests for every tool. Sample server: `code/agents/mcp-orders-server`.

*Engineer Verduga*
