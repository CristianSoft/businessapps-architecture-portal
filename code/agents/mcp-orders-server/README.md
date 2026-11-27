# MCP Orders Server

A Model Context Protocol server that exposes **business-level order operations** as tools for any MCP client: Copilot Studio, Foundry agents, GitHub Copilot or Claude. It implements [ADR-005](../../../technical/adr/adr-005-mcp-for-agent-tools.md).

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    CS["Copilot Studio agent"] -->|MCP over Streamable HTTP| APIM["API Management<br/>OAuth · quotas · logs"]
    FD["Foundry agent"] --> APIM
    APIM --> MCP["mcp-orders-server<br/>(Container Apps)"]:::accent
    MCP --> ERP["ERP Orders API"]
```

## Tools

| Tool | Type | Description |
|---|---|---|
| `get_order_status` | Read | Status, promised date and blocking reason for an order |
| `list_customer_orders` | Read | Recent orders for a customer account |
| `create_return_request` | Write | Opens a return (RMA) for an order line; validated server-side and idempotent per order line |

## Run locally

```bash
npm install
npm run build
ORDERS_API_BASE_URL=http://localhost:7071/api npm start
# MCP endpoint: http://localhost:3000/mcp
```

Test with the MCP Inspector: `npx @modelcontextprotocol/inspector` → connect to `http://localhost:3000/mcp`.

## Connect from Copilot Studio

1. In the agent, go to **Tools → Add a tool → Model Context Protocol**.
2. Enter the server URL (the APIM endpoint in production) and configure OAuth 2.0 authentication.
3. Copilot Studio discovers the tools and their descriptions; generative orchestration chooses them from those descriptions.

## Design choices

- **Curated tools, not CRUD.** Each tool maps to a business intention with a precise description.
- **Input validation with Zod.** The model's arguments are never trusted.
- **Idempotency key** on writes (`orderNumber + lineNumber`) so that a retried call does not create duplicate returns.
- **Stateless Streamable HTTP**, so the server scales horizontally behind APIM.

*Engineer Verduga*
