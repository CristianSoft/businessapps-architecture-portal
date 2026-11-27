# Code

Deployable, working samples that back the portal's architecture guidance. Each folder is self-contained, with its own README.

| Folder | What it contains | Related guidance |
|---|---|---|
| [alm/](alm/) | GitHub Actions and Azure DevOps pipelines for Power Platform solutions (export, unpack, pack, check, import) | [docs/08](../docs/08-alm-and-devops.md), [Copilot Studio ALM](../technical/implementation-guides/copilot-studio-alm.md) |
| [agents/declarative-agent/](agents/declarative-agent/) | Microsoft 365 Copilot declarative agent package (manifest, instructions, capabilities) | [docs/03](../docs/03-copilot-and-agent-architecture.md) |
| [agents/mcp-orders-server/](agents/mcp-orders-server/) | TypeScript MCP server exposing order operations as agent tools | [ADR-005](../technical/adr/adr-005-mcp-for-agent-tools.md) |
| [dataverse/Plugins/](dataverse/Plugins/) | C# Dataverse plug-in enforcing a discount-limit invariant | [ADR-004](../technical/adr/adr-004-server-side-business-logic.md) |
| [dataverse/ServiceBusConsumer/](dataverse/ServiceBusConsumer/) | Azure Function (.NET isolated) processing Dataverse messages from Service Bus | [ADR-003](../technical/adr/adr-003-dataverse-async-integration.md) |
| [dataverse/webapi-client/](dataverse/webapi-client/) | TypeScript Dataverse Web API client with managed identity and 429 retry | [docs/05](../docs/05-dataverse-design-guide.md) |
| [governance/](governance/) | PowerShell for environment provisioning and DLP reporting | [docs/04](../docs/04-power-platform-governance.md) |
| [infrastructure/](infrastructure/) | Bicep for the Azure side of the landing zone | [RA-03](../technical/reference-architectures/ra-03-power-platform-landing-zone.md) |

> All samples use placeholder names (`contoso`, `ctso_`) and contain no secrets. Configuration comes from environment variables, Key Vault or pipeline variables.

*Engineer Verduga*
