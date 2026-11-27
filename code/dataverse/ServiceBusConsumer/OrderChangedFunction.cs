// OrderChangedFunction: consumes Dataverse RemoteExecutionContext messages posted to a Service Bus
// topic by a Dataverse service endpoint (ADR-003) and forwards order changes to the ERP idempotently.
// Author: Engineer Verduga
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Contoso.Integration;

public sealed class OrderChangedFunction(IHttpClientFactory httpFactory, ILogger<OrderChangedFunction> log)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    [Function(nameof(OrderChangedFunction))]
    public async Task Run(
        [ServiceBusTrigger("sbt-dataverse-changes", "sub-erp", Connection = "ServiceBus", AutoCompleteMessages = false)]
        ServiceBusReceivedMessage message,
        ServiceBusMessageActions actions,
        CancellationToken ct)
    {
        // Dataverse sets these application properties on every message it posts.
        message.ApplicationProperties.TryGetValue("http://schemas.microsoft.com/xrm/2011/Claims/EntityLogicalName", out var entity);
        message.ApplicationProperties.TryGetValue("http://schemas.microsoft.com/xrm/2011/Claims/RequestName", out var requestName);
        var correlationId = message.CorrelationId ?? message.MessageId;

        using var scope = log.BeginScope(new { correlationId, entity, requestName });

        if (!string.Equals(entity as string, "salesorder", StringComparison.OrdinalIgnoreCase))
        {
            await actions.CompleteMessageAsync(message, ct); // not for this subscriber
            return;
        }

        OrderPayload? payload;
        try
        {
            payload = RemoteContextParser.ParseSalesOrder(message.Body.ToString());
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Malformed message; dead-lettering.");
            await actions.DeadLetterMessageAsync(message, deadLetterReason: "MalformedPayload", deadLetterErrorDescription: ex.Message, cancellationToken: ct);
            return;
        }

        var client = httpFactory.CreateClient("erp");
        using var request = new HttpRequestMessage(HttpMethod.Put, $"salesorders/{payload!.OrderNumber}")
        {
            Content = JsonContent.Create(payload, options: Json)
        };
        // PUT with the business key + the Dataverse version number makes the call idempotent and ordered.
        request.Headers.Add("x-correlation-id", correlationId);
        request.Headers.Add("If-Match", $"\"{payload.VersionNumber}\"");

        var response = await client.SendAsync(request, ct);

        switch (response.StatusCode)
        {
            case HttpStatusCode.OK or HttpStatusCode.Created or HttpStatusCode.NoContent:
                await actions.CompleteMessageAsync(message, ct);
                log.LogInformation("Order {OrderNumber} synced to ERP.", payload.OrderNumber);
                break;

            case HttpStatusCode.PreconditionFailed:
                // The ERP already holds a newer version: this message is stale and can be dropped safely.
                await actions.CompleteMessageAsync(message, ct);
                log.LogWarning("Stale update for {OrderNumber} ignored.", payload.OrderNumber);
                break;

            case HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity:
                // Business validation failure: retrying will not help.
                await actions.DeadLetterMessageAsync(message, deadLetterReason: "ErpValidation",
                    deadLetterErrorDescription: await response.Content.ReadAsStringAsync(ct), cancellationToken: ct);
                break;

            default:
                // Transient (429/5xx): abandon so Service Bus redelivers; after MaxDeliveryCount it goes to the DLQ.
                log.LogWarning("Transient ERP failure {Status}; abandoning for retry.", (int)response.StatusCode);
                await actions.AbandonMessageAsync(message, cancellationToken: ct);
                break;
        }
    }
}

public sealed record OrderPayload(string OrderNumber, string CustomerAccount, decimal TotalAmount, string Currency, long VersionNumber);

public static class RemoteContextParser
{
    /// <summary>
    /// Parses the JSON-formatted RemoteExecutionContext (service endpoint message format = JSON)
    /// and extracts the fields needed by the ERP.
    /// </summary>
    public static OrderPayload ParseSalesOrder(string body)
    {
        using var doc = JsonDocument.Parse(body);
        var target = doc.RootElement
            .GetProperty("InputParameters")
            .EnumerateArray()
            .First(p => p.GetProperty("key").GetString() == "Target")
            .GetProperty("value");

        string Get(string name) => target.GetProperty("Attributes").EnumerateArray()
            .FirstOrDefault(a => a.GetProperty("key").GetString() == name)
            .GetProperty("value").ToString();

        return new OrderPayload(
            OrderNumber: Get("ordernumber"),
            CustomerAccount: Get("ctso_customeraccount"),
            TotalAmount: decimal.Parse(Get("totalamount_value") is { Length: > 0 } v ? v : "0"),
            Currency: Get("ctso_currencycode"),
            VersionNumber: long.Parse(Get("versionnumber") is { Length: > 0 } ver ? ver : "0"));
    }
}
