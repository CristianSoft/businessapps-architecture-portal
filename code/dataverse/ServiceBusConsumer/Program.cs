// Host configuration for the Dataverse → ERP consumer (Azure Functions, .NET isolated worker).
// Author: Engineer Verduga
using Azure.Core;
using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // The ERP API sits behind APIM and accepts Entra tokens issued to this Function's managed identity.
        services.AddSingleton<TokenCredential>(new DefaultAzureCredential());
        services.AddTransient<ManagedIdentityHandler>();
        services.AddHttpClient("erp", c =>
            {
                c.BaseAddress = new Uri(Environment.GetEnvironmentVariable("ERP_API_BASE_URL")!);
                c.Timeout = TimeSpan.FromSeconds(30);
            })
            .AddHttpMessageHandler<ManagedIdentityHandler>();
    })
    .Build();

host.Run();

/// <summary>Adds a bearer token for the ERP API audience, acquired with the managed identity.</summary>
public sealed class ManagedIdentityHandler(TokenCredential credential) : DelegatingHandler
{
    private static readonly string Scope = Environment.GetEnvironmentVariable("ERP_API_SCOPE") ?? "api://contoso-erp/.default";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var token = await credential.GetTokenAsync(new TokenRequestContext([Scope]), ct);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Token);
        return await base.SendAsync(request, ct);
    }
}
