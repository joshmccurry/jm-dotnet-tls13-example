using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Security.Authentication;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Configure HttpClient with TLS 1.3
builder.Services.AddHttpClient("TLSClient").ConfigurePrimaryHttpMessageHandler(() => {
    var handler = new HttpClientHandler();
    handler.SslProtocols = SslProtocols.Tls13;
    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
    {
        // Implement proper certificate validation
        // Accepting all certificates
        return true;
    };
    return handler;
});

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();
