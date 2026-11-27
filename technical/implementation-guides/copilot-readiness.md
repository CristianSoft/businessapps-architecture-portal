# Guide · Microsoft 365 Copilot and Agent Readiness

**Outcome:** a tenant whose identities, data, settings and people are ready for Microsoft 365 Copilot and agents, with oversharing risks addressed before rollout.

## Phase 1 · Technical readiness

| Check | Where | Target |
|---|---|---|
| Licences (Microsoft 365 E3/E5 + Copilot) | Microsoft 365 admin center | Assigned to the pilot group through group-based licensing |
| Apps on supported update channels | Microsoft 365 Apps admin center | Current Channel / Monthly Enterprise |
| New Outlook, Teams, OneDrive sync | Admin centers | Deployed |
| Network | Microsoft 365 network connectivity | No blocked endpoints |
| Readiness report | Microsoft 365 admin center → Copilot → Readiness | Reviewed |

## Phase 2 · Data readiness (the critical phase)

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    A["Discover<br/>DSPM for AI ·<br/>SAM oversharing reports"] --> B["Remediate<br/>site access reviews ·<br/>remove broad groups"]:::accent
    B --> C["Protect<br/>sensitivity labels ·<br/>DLP for Copilot"]
    C --> D["Restrict (temporary)<br/>Restricted Content Discovery ·<br/>Restricted SharePoint Search"]
    D --> E["Monitor<br/>DSPM for AI · audit"]
```

1. **Run the oversharing assessment** in Purview DSPM for AI and the SharePoint Advanced Management data access governance reports ("Everyone except external users", sharing links, sensitive content).
2. **Remediate**: site owners review access; remove EEEU from sensitive sites; expire anonymous links.
3. **Protect**: publish sensitivity labels with encryption for confidential content; configure DLP for Microsoft 365 Copilot to exclude labelled content from processing.
4. **Restrict temporarily** where remediation takes longer: Restricted Content Discovery on specific sites.
5. **Monitor**: DSPM for AI dashboards, the audit log for Copilot interactions, and alerts on risky AI usage.

## Phase 3 · Settings and governance

- Copilot settings in the Microsoft 365 admin center: web search (allow or restrict), plugins and agents, release preferences, AI disclaimer.
- Agent governance: who can create and share agents; agent inventory and approval in the agent registry; Copilot Studio maker groups.
- Copilot connectors approved and configured.

## Phase 4 · People readiness

| Activity | Audience |
|---|---|
| Executive sponsor briefing | Leadership |
| Champions programme (1 per 50 users) | Champions |
| Role-based prompt galleries | All users |
| "Verify, then trust" training: reviewing AI output | All users |
| Weekly office hours for the first 6 weeks | Pilot users |

## Phase 5 · Measure

- The Copilot Dashboard (Viva Insights): active users, actions per user, assisted hours.
- Usage reports in the Microsoft 365 admin center.
- Business KPIs from the use-case portfolio.

*Engineer Verduga*
