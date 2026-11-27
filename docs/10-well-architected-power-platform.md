# 10 · Well-Architected for Power Platform

> **Purpose:** to apply the Power Platform Well-Architected framework to Business Applications and intelligent workloads. I use these pillar checklists in every design review.

## 1. The five pillars

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    W["Workload"]:::accent
    W --- R["Reliability"]
    W --- S["Security"]
    W --- O["Operational<br/>Excellence"]
    W --- P["Performance<br/>Efficiency"]
    W --- X["Experience<br/>Optimization"]
```

## 2. Pillar checklists

### Reliability

- [ ] Critical flows identified, with failure mode analysis per flow.
- [ ] Retry policies and error-handling scopes (`Try / Catch / Finally`) in all flows.
- [ ] Integrations are asynchronous with dead-letter handling.
- [ ] API limits modelled (Dataverse service protection, connector throttling, Power Automate request limits).
- [ ] Backup and restore tested (environment backup, Microsoft 365 Backup for SharePoint knowledge).
- [ ] Agent fallback topic and human escalation path defined.

### Security

- [ ] Least-privilege roles; application users per integration.
- [ ] DLP policies applied and validated.
- [ ] Secrets in Key Vault via environment variables.
- [ ] Conditional Access policies cover the workload's users and agents.
- [ ] Sensitive data classified and labelled; column security on PII.
- [ ] Prompt injection and oversharing threats assessed for AI features.

### Operational excellence

- [ ] All components are in solutions under source control.
- [ ] Automated pipelines deploy every environment; no manual production changes.
- [ ] Application Insights is connected for Dataverse, Copilot Studio and code apps.
- [ ] Runbooks exist for common incidents.
- [ ] Release-wave impact review process defined.

### Performance efficiency

- [ ] Forms load fewer than 25 controls and tabs load lazily.
- [ ] Queries use `$select` and filtered views; no unbounded `ListRows`.
- [ ] Canvas apps use delegable queries, `Concurrent()` and named formulas.
- [ ] Plug-ins are under 2 s synchronously; heavy work is async.
- [ ] Agent latency measured; knowledge sources sized appropriately.

### Experience optimization

- [ ] Designed around user tasks, validated with real users.
- [ ] Accessibility (contrast, keyboard, screen reader labels) tested.
- [ ] Responsive layouts for mobile where needed.
- [ ] AI output is transparent (citations, disclaimers) and lets users give feedback.
- [ ] Adoption measured (usage analytics, Copilot dashboards).

## 3. Intelligent application workloads

Additional considerations when the workload includes AI:

| Pillar | AI-specific consideration |
|---|---|
| Reliability | Non-determinism: design for variable output, validate structured outputs with schemas, fall back to deterministic paths |
| Security | Grounding data permissions, prompt injection, data exfiltration through tools |
| Operational excellence | Evaluation pipelines, prompt and instruction versioning, model version pinning and update testing |
| Performance | Token and credit budgets, response latency, caching frequent answers |
| Experience | Set user expectations, keep a human in control, make AI output easy to correct |

## 4. Review scoring

I score each pillar from 1 to 5 and track it over time:

| Score | Meaning |
|---|---|
| 1 | Not addressed |
| 2 | Addressed informally |
| 3 | Defined and partially implemented |
| 4 | Implemented and verified |
| 5 | Automated and continuously measured |

## References

- Power Platform Well-Architected: `learn.microsoft.com/power-platform/well-architected`
- Intelligent application workloads: `learn.microsoft.com/power-platform/well-architected/intelligent-application`

*Engineer Verduga*
