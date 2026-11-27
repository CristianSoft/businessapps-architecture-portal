# Architecture Review Checklist

## Business alignment
- [ ] Business outcomes and KPIs defined, with baselines.
- [ ] Scope and out-of-scope signed off.
- [ ] Fit-gap complete; every customisation justified.

## Application
- [ ] Standard D365 functionality used wherever possible.
- [ ] Each component has a single clear responsibility.
- [ ] Business logic placed according to the rule "must always hold → server-side".
- [ ] App types chosen deliberately (model-driven / canvas / code app / Pages).

## Data
- [ ] Data model reviewed; standard tables reused.
- [ ] Alternate keys defined for integrated tables.
- [ ] Data ownership (master) defined per entity.
- [ ] Migration strategy and volumes documented.
- [ ] Retention, archiving and capacity estimated.

## Integration
- [ ] Interface catalogue complete (pattern, volume, SLA, error handling, owner).
- [ ] Idempotency and retry designed.
- [ ] API limits evaluated.
- [ ] Monitoring and alerting per interface.

## Security
- [ ] Access matrix → BUs, roles, teams, column security.
- [ ] Integration identities use managed identity or certificates.
- [ ] DLP policy impact verified.
- [ ] Conditional Access covers users and agents.

## AI
- [ ] Agent design canvas complete for every agent.
- [ ] Knowledge sources owned and permission-checked.
- [ ] Evaluation plan and thresholds defined.
- [ ] Responsible AI impact assessment done for the risk tier.

## ALM and operations
- [ ] Solution segmentation and publisher defined.
- [ ] Pipelines for every environment.
- [ ] Environment variables and connection references used.
- [ ] Support model and runbooks defined.

## Licensing and cost
- [ ] Licence impact table reviewed by procurement.
- [ ] Capacity (database, file, log, Copilot Credits) forecast.

*Engineer Verduga*
