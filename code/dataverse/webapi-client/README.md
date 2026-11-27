# Dataverse Web API Client (TypeScript)

A small, dependency-light client that shows the practices I expect in every Dataverse integration:

| Practice | Where |
|---|---|
| Token-based auth with managed identity (no secrets) | `DefaultAzureCredential` |
| Handling service protection limits (`429` + `Retry-After`) | `send()` retry loop |
| Idempotent writes with alternate keys | `upsertByKey()` |
| Paging with `odata.maxpagesize` and `@odata.nextLink` | `list()` |
| `$select` on every query | Caller passes an explicit select |
| Custom APIs for business operations | `callAction()` |

```bash
npm install @azure/identity
npx tsc dataverseClient.ts --target es2022 --module nodenext --moduleResolution nodenext
DATAVERSE_URL=https://contoso.crm.dynamics.com node dataverseClient.js
```

The identity needs an **application user** in the environment with a least-privilege security role.

*Engineer Verduga*
