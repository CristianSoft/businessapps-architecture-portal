# AI Agent Release Checklist

## Design
- [ ] Agent design canvas complete and approved.
- [ ] Risk tier assigned; impact assessment complete for Medium/High.
- [ ] Named business owner and technical owner.

## Build
- [ ] Agent inside a solution, with environment variables and connection references.
- [ ] Instructions reviewed (role, boundaries, escalation, refusals).
- [ ] Tool and topic descriptions are clear, specific and non-overlapping.
- [ ] Writes go through deterministic tools with server-side validation.
- [ ] Authentication configured; no unauthenticated access to internal data.

## Knowledge
- [ ] Sources owned, current and permission-checked.
- [ ] Oversharing remediated for SharePoint sources.
- [ ] Sensitivity labels and DLP respected.

## Quality
- [ ] Test set covers happy path, edge cases, out-of-scope, permissions and prompt injection.
- [ ] Pass rate meets the threshold; safety cases at 100 %.
- [ ] Load or latency test for voice and high-volume agents.

## Operations
- [ ] Analytics and Application Insights connected.
- [ ] Feedback capture enabled.
- [ ] Kill switch documented (unpublish channel / disable connection).
- [ ] Cost per session estimated and alerts configured.
- [ ] User-facing AI disclosure in place.

*Engineer Verduga*
