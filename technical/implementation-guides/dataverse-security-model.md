# Guide · Designing the Dataverse Security Model

**Outcome:** a documented and implemented security model (business units, roles, teams, column security) that satisfies the data access requirements with the least complexity.

## Step 1 · Capture data access requirements

Build an access matrix per persona and table:

| Persona | Account | Opportunity | Case | Invoice (virtual) | Salary (column) |
|---|---|---|---|---|---|
| Sales rep | Read org, write own | CRUD own BU | Read own accounts | Read | — |
| Sales manager | Read org | CRUD BU + children | Read BU | Read | — |
| Service rep | Read org | — | CRUD BU | Read | — |
| HR partner | — | — | — | — | Read/write |
| Integration (ERP) | Upsert | — | — | — | — |

## Step 2 · Business units

- Start with **one root BU**. Add child BUs only where data must be **partitioned** (for example separate legal entities or regions that must not see each other's opportunities).
- With **matrix data access** (modernised business units), assign roles in other BUs instead of creating overlapping hierarchies.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    ROOT["Contoso (root)"]:::accent --> NA["North America"]
    ROOT --> LATAM["Latin America"]
    LATAM --> EC["Ecuador"]
    LATAM --> CO["Colombia"]
```

## Step 3 · Roles

- Copy minimum-privilege roles: **Basic User** plus additive, app-specific roles (`CTSO Sales Rep`, `CTSO Sales Manager`).
- **Additive design:** a user's effective privileges are the union of all roles, so keep roles small and composable.
- Integration roles get exactly the tables and privileges they need, at organisation level, with no UI privileges.

## Step 4 · Teams

| Team type | Use |
|---|---|
| Entra ID security group team | Membership managed in Entra; assign roles to the team |
| Owner team | Owns records (for example a queue of shared accounts) |
| Access team | Ad-hoc per-record collaboration (deal teams) via team templates |

## Step 5 · Column security

1. Enable column security on sensitive columns (for example `ctso_salary`, `ctso_taxid`).
2. Create column security profiles (`HR Read/Write`, `Finance Read`) and assign them to Entra group teams.

## Step 6 · Test with real personas

- Create test users per persona; run scripted scenarios (list views, search, Copilot questions, agent queries).
- **Include Copilot and agents in the test:** ask Copilot about a record the persona should not see and verify that no data is returned.

## Step 7 · Document

Publish the access matrix, BU diagram, role inventory and the team-to-group mapping in the solution blueprint.

*Engineer Verduga*
