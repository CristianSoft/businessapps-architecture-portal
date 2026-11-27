# 08 · ALM and DevOps for Business Applications

> **Purpose:** how solutions, agents, configuration and infrastructure move from a developer's environment to production in a repeatable, auditable way.

## 1. ALM building blocks

| Concept | Description |
|---|---|
| **Solution** | Container for components (tables, apps, flows, agents, plug-ins, web resources). *Unmanaged* in DEV, *managed* everywhere else. |
| **Publisher** | Owner of the solution, with a prefix (`ctso_`). Use one per organisation. |
| **Solution layering** | Managed layers stack on the system layer; the unmanaged layer sits on top. Unmanaged changes in production create the "active layer" problem. |
| **Environment variables** | Per-environment configuration values (URLs, IDs, feature flags), including Key Vault secret references. |
| **Connection references** | Indirection between flows/agents and connections, bound at deploy time. |
| **Deployment settings file** | JSON that supplies environment variable values and connection references for an unattended import. |
| **Power Platform CLI (`pac`)** | Export, unpack, pack, import, check, test, and manage environments. |
| **Pipelines** | Power Platform Pipelines (in-product) or Azure DevOps / GitHub Actions with the Build Tools. |

## 2. Reference pipeline

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    DEV["DEV environment<br/>(unmanaged)"] -->|"pac solution export<br/>+ unpack"| GIT[("Git repo<br/>source-controlled<br/>solution")]
    GIT -->|PR + review| CI["CI build<br/>pack managed · solution checker ·<br/>unit tests · agent eval"]:::accent
    CI --> ART[("Artifact<br/>managed .zip")]
    ART -->|"import + settings"| TEST["TEST / UAT"]
    TEST -->|approval gate| PROD["PROD"]:::accent
    ART -->|"import + settings"| PROD
```

### Steps in detail

1. **Export** the unmanaged solution from DEV (`pac solution export`), then **unpack** it (`pac solution unpack --processCanvasApps`) and commit to a feature branch.
2. **Pull request** → code review, automated checks.
3. **Build**: `pac solution pack --packagetype Managed`, run **solution checker** (`pac solution check`), plug-in unit tests (`dotnet test`), PCF build, Copilot Studio agent evaluation.
4. **Release to TEST**: import the managed solution with the deployment settings file; run smoke tests.
5. **Approval gate** (business + technical) → **release to PROD**.
6. **Post-deployment**: activate flows, verify connection references, run health checks, tag the release in Git.

The full YAML for GitHub Actions and Azure DevOps is in [code/alm/](../code/alm/).

## 3. Solution segmentation strategy

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart TB
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    CORE["ctso_Core<br/>tables · security roles ·<br/>env variables · choices"]:::accent
    PLG["ctso_Plugins<br/>assemblies · custom APIs"]
    APPS["ctso_Apps<br/>model-driven · canvas ·<br/>code apps"]
    FLOWS["ctso_Automation<br/>cloud flows · connection refs"]
    AGT["ctso_Agents<br/>Copilot Studio agents ·<br/>topics · tools"]
    CORE --> PLG --> APPS
    CORE --> FLOWS
    CORE --> AGT
    FLOWS --> AGT
```

- Segment by **deployment cadence and dependency**, not by team.
- Lower layers (Core) change rarely; upper layers (Agents, Apps) change often.
- Never create circular dependencies; check with `pac solution check` and the dependency viewer.

## 4. Branching and versioning

- **Trunk-based development** with short-lived feature branches.
- **Solution version** `major.minor.build.revision`. The pipeline sets the build number automatically (`pac solution version --buildversion`).
- **Release tags** in Git match the deployed solution version.
- **Hotfix** process: a branch from the release tag, a patch solution (or full upgrade), then back-merged.

## 5. ALM for Copilot Studio agents

| Element | ALM practice |
|---|---|
| Agent, topics, tools, knowledge references | Inside a solution, exported as YAML (unpacked) |
| Connections | Connection references, bound per environment |
| Endpoints, IDs, feature flags | Environment variables |
| Knowledge files | In the solution; large corpora indexed per environment |
| Channels and authentication settings | Documented, set per environment (some are not solution-aware; script them) |
| Evaluations | Test sets in source control, run after every import in TEST |
| Publishing | Publish after import (`pac copilot publish`) |

## 6. ALM for F&O (summary)

F&O uses a different toolchain: X++ models in Azure DevOps (Git or TFVC), build via the Dynamics 365 Unified Operations build tools / UDE, deployable packages, and deployment through LCS or PPAC. Data and configuration move with **Data management packages** and **configuration data projects**. See the *d365fo-integration-patterns* repository for details.

## 7. Infrastructure as code

Azure resources used by Business Apps (Functions, Service Bus, APIM, Key Vault, App Insights) are deployed with **Bicep** in the same release pipeline. Power Platform environments can be created with `pac admin create` or the Power Platform Terraform provider. See [code/infrastructure/](../code/infrastructure/).

## 8. Quality gates

| Gate | Tool | Blocks on |
|---|---|---|
| Static analysis (solution) | Solution checker | Critical / high issues |
| Static analysis (code) | Roslyn analysers, ESLint | Errors |
| Unit tests | xUnit / FakeXrmEasy, Jest | Any failure |
| Agent evaluation | Copilot Studio test sets / Foundry evaluations | Pass rate below threshold |
| Security | Secret scanning, dependency scanning | Any finding |
| Approval | Pipeline environment approvals | No approval |

## References

- ALM with Power Platform: `learn.microsoft.com/power-platform/alm`
- Power Platform CLI: `learn.microsoft.com/power-platform/developer/cli/introduction`
- Pipelines in Power Platform: `learn.microsoft.com/power-platform/alm/pipelines`
- GitHub Actions for Power Platform: `learn.microsoft.com/power-platform/alm/devops-github-actions`

*Engineer Verduga*
