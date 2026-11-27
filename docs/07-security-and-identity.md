# 07 · Security and Identity

> **Purpose:** an end-to-end security architecture for Business Applications covering people, services and agents. It follows Zero Trust: verify explicitly, use least privilege, assume breach.

## 1. Layers of control

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    L1["IDENTITY<br/>Entra ID · MFA ·<br/>Conditional Access · PIM ·<br/>Agent ID"]:::accent
    L2["TENANT<br/>tenant isolation ·<br/>admin roles · licences"]
    L3["ENVIRONMENT<br/>security groups ·<br/>IP firewall · CMK"]
    L4["DATA<br/>BUs · roles · teams ·<br/>column security"]
    L5["CONNECTOR<br/>DLP · endpoint filtering ·<br/>connection references"]
    L6["INFORMATION<br/>Purview labels · DLP ·<br/>audit · retention"]
    L1 --> L2 --> L3 --> L4 --> L5 --> L6
```

## 2. Identity types and how to secure them

| Identity | Example | Controls |
|---|---|---|
| Employee | Sales rep in D365 Sales | MFA, Conditional Access (compliant device, location), Dataverse roles via Entra group teams |
| Privileged admin | Power Platform admin | PIM just-in-time activation, phishing-resistant MFA, separate admin account |
| External user | Customer on Power Pages | Entra External ID / B2C, table permissions and web roles |
| Guest | Partner in Teams-based app | Cross-tenant access settings, access reviews |
| Application (integration) | Middleware writing to Dataverse | App registration + **application user** with custom role, certificate or managed identity, no secrets in code |
| Managed identity | Azure Function calling Dataverse | Power Platform managed identity / federated credentials |
| Agent | Autonomous Copilot Studio agent | Microsoft Entra Agent ID, scoped permissions, owner/sponsor, access reviews, Conditional Access for agents |

## 3. Service-to-service authentication pattern

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
sequenceDiagram
    autonumber
    participant F as Azure Function<br/>(managed identity)
    participant E as Microsoft Entra ID
    participant D as Dataverse Web API
    F->>E: Request token (scope: https://org.crm.dynamics.com/.default)
    E-->>F: Access token (app identity)
    F->>D: POST /api/data/v9.2/accounts (Bearer token)
    D->>D: Resolve application user → security role
    D-->>F: 204 No Content / OData-EntityId
```

**Rules:** one application user per integration (never shared), a role with exactly the privileges required, certificates or managed identity instead of client secrets, credentials in Key Vault, and rotation automated.

## 4. Conditional Access baseline for Business Apps

| Policy | Target | Grant |
|---|---|---|
| Require MFA for all users | All cloud apps | MFA |
| Block legacy authentication | All | Block |
| Require compliant or hybrid-joined device for D365 / Power Platform | Dynamics CRM, Power Apps, Power Automate | Compliant device |
| Admin protection | Admin roles | Phishing-resistant MFA + PIM |
| Risk-based sign-in | All | MFA on medium risk, block on high (ID Protection) |
| Session control | Unmanaged devices | App-enforced restrictions / Defender for Cloud Apps |
| Agents | Agent identities | Restrict resources and locations; block risky agents |

## 5. Securing Copilot and agents

1. **Fix oversharing before Copilot.** Copilot respects permissions, so overshared SharePoint content becomes overshared answers. Use SharePoint Advanced Management (site access reviews, restricted content discovery) and Purview DSPM for AI.
2. **Sensitivity labels** on documents and on Dataverse/Fabric data. Copilot output inherits the label.
3. **Authentication for every agent** that touches internal data. Block "No authentication" via agent DLP except for approved public agents.
4. **Least-privilege tools**: connectors use connection references with service accounts that hold only the required scope, or user-delegated auth.
5. **Prompt injection defences**: Azure AI Content Safety / Prompt Shields, instructions that refuse to follow content-embedded instructions, server-side validation of every write, confirmation on destructive actions.
6. **Audit**: Copilot interactions and agent actions in the Purview audit log; Dataverse auditing for record changes made by agents.

## 6. Threat model for an agent (STRIDE summary)

| Threat | Example | Mitigation |
|---|---|---|
| Spoofing | A user impersonates another to get data | Entra auth, no user identifiers taken from the prompt |
| Tampering | Indirect prompt injection in a document tells the agent to change a record | Content Safety, write validation, human approval |
| Repudiation | "The agent did it" | Audit log with agent identity and correlation ID |
| Information disclosure | The agent reveals data from overshared sites | Oversharing remediation, labels, DLP for Copilot |
| Denial of service | Message flooding exhausts credits | Rate limits in APIM, capacity alerts |
| Elevation of privilege | The agent's tool runs with an admin connection | Least-privilege connection, Agent ID scoping |

## 7. Compliance and data residency

- Choose the **environment region** to match residency requirements. Copilot features may process data in other geographies unless *cross-geo data movement* is disabled, so document this decision.
- **Customer Lockbox** and **customer-managed keys** for regulated workloads.
- **Retention and deletion**: Dataverse long-term retention, Purview retention for Copilot interactions.

## References

- Power Platform security: `learn.microsoft.com/power-platform/admin/security`
- Microsoft Entra Agent ID: `learn.microsoft.com/entra/agent-id`
- Copilot data protection: `learn.microsoft.com/copilot/microsoft-365/microsoft-365-copilot-privacy`
- Purview DSPM for AI: `learn.microsoft.com/purview/ai-microsoft-purview`

*Engineer Verduga*
