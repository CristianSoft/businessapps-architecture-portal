# Infrastructure (Bicep)

The Azure resources that Business Applications depend on, from [RA-03](../../technical/reference-architectures/ra-03-power-platform-landing-zone.md).

| Resource | Purpose | Security posture |
|---|---|---|
| Log Analytics + Application Insights | Telemetry for Functions, Dataverse plug-ins and Copilot Studio | Local auth disabled (Entra only) |
| Key Vault | Secrets referenced by Power Platform environment variables | RBAC, purge protection, private in PROD |
| Service Bus topic `sbt-dataverse-changes` | Dataverse service endpoint target | Send-only SAS for Dataverse; consumers use managed identity |
| Function App (Flex Consumption) | Dataverse → ERP consumer | System-assigned managed identity; identity-based storage |

## Deploy

```bash
az group create -n rg-bizapps-dev -l eastus2
az deployment group create -g rg-bizapps-dev -f main.bicep \
  -p stage=dev keyVaultAdminsGroupId=<entra-group-object-id>
```

Validate without deploying with `az deployment group what-if`, using the same parameters.

*Engineer Verduga*
