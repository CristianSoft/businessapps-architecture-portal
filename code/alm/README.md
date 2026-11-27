# ALM Pipelines for Power Platform

| File | Purpose |
|---|---|
| [github-actions/export-solution.yml](github-actions/export-solution.yml) | Manually triggered: export the unmanaged solution from DEV, unpack it and open a PR |
| [github-actions/deploy-solution.yml](github-actions/deploy-solution.yml) | On merge to `main`: pack managed, run solution checker, deploy to TEST, then PROD after approval |
| [azure-devops/azure-pipelines.yml](azure-devops/azure-pipelines.yml) | The same flow in Azure DevOps using the Power Platform Build Tools |
| [deploymentSettings/test.json](deploymentSettings/test.json) | Environment variables and connection references for TEST |

## Required secrets / variables

| Name | Description |
|---|---|
| `PP_TENANT_ID` | Entra tenant ID |
| `PP_APP_ID` | App registration (application user in each environment) using federated credentials (OIDC) |
| `PP_DEV_URL` / `PP_TEST_URL` / `PP_PROD_URL` | Environment URLs |

The GitHub workflows authenticate with **workload identity federation** (no client secret), consistent with [ADR-006](../../technical/adr/adr-006-managed-identity-integration.md).

*Engineer Verduga*
