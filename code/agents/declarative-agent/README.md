# Declarative Agent: Sales Policy Advisor

A Microsoft 365 Copilot **declarative agent** that answers sellers' questions about pricing, discount and contract policy from a curated SharePoint site. It can also check an order's status through an API plug-in.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    U(["Seller in M365 Copilot"]) --> DA["Sales Policy Advisor<br/>declarative agent"]:::accent
    DA --> SP["SharePoint<br/>/sites/sales-policy"]
    DA --> API["Orders API plug-in<br/>(OpenAPI via APIM)"]
```

## Package contents

| File | Purpose |
|---|---|
| `appPackage/manifest.json` | Microsoft 365 app manifest that registers the declarative agent |
| `appPackage/declarativeAgent.json` | Agent definition: instructions, knowledge (capabilities), conversation starters, actions |
| `appPackage/instruction.txt` | The agent's instructions, kept in a separate file for readable diffs |
| `appPackage/ai-plugin.json` | API plug-in manifest describing the order-status function |
| `appPackage/openapi.yaml` | OpenAPI description of the Orders API |

## Deploy

1. Add `color.png` (192×192) and `outline.png` (32×32) icons to `appPackage/`.
2. Zip the contents of `appPackage/`.
3. Upload it through Microsoft 365 Agents Toolkit (`Provision`) or the Teams admin center / Microsoft 365 admin center (Integrated apps).

## Design notes

- **No custom orchestration** is needed, so a declarative agent is the lightest option (see [docs/03](../../../docs/03-copilot-and-agent-architecture.md)).
- Knowledge is **scoped to one curated site**, so answers stay authoritative and permission-trimmed.
- The plug-in function is **read-only**. Any write would require a confirmation card and server-side validation.

*Engineer Verduga*
