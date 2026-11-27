# Service Bus Consumer: Dataverse → ERP

An Azure Function (.NET 8 isolated) that processes Dataverse change messages from a Service Bus topic subscription and synchronises sales orders to the ERP. It implements [ADR-003](../../../technical/adr/adr-003-dataverse-async-integration.md).

## Message handling matrix

| ERP response | Action | Why |
|---|---|---|
| 200 / 201 / 204 | Complete | Success |
| 412 Precondition Failed | Complete + warning | The ERP already has a newer version, so this message is stale |
| 400 / 422 | Dead-letter (`ErpValidation`) | Business error; retry is pointless; needs human review |
| 429 / 5xx / timeout | Abandon | Transient; Service Bus redelivers up to `MaxDeliveryCount`, then dead-letters |
| Malformed body | Dead-letter (`MalformedPayload`) | Poison message |

## Configuration

| Setting | Example |
|---|---|
| `ServiceBus__fullyQualifiedNamespace` | `sb-contoso-int.servicebus.windows.net` (identity-based connection) |
| `ERP_API_BASE_URL` | `https://api.contoso.com/erp/v1/` |
| `ERP_API_SCOPE` | `api://contoso-erp/.default` |

## Dataverse side

1. Plug-in Registration Tool → **Register New Service Endpoint** → Azure Service Bus **Topic**, message format **JSON**, using a SAS key scoped to *Send* only (or a managed identity where supported).
2. Register an **asynchronous** step on `salesorder` *Update*, with filtering attributes, against the service endpoint.

*Engineer Verduga*
