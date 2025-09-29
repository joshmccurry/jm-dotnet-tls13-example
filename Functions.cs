using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace jm_dotnet_tls13_example;

public class Functions
{
    private readonly ILogger<Functions> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public Functions(ILogger<Functions> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    [Function("TLSCheck")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        try
        {
            // Create HTTP client configured for TLS 1.3
            var httpClient = _httpClientFactory.CreateClient("TLS13Client");
            
            var graphUrl = "https://graph.microsoft.com/v1.0/";

            _logger.LogInformation($"Making TLS 1.3 request to: {graphUrl}");
            
            // Make the HTTP request
            var response = await httpClient.GetAsync(graphUrl);
            var content = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation($"Response status: {response.StatusCode}");
            _logger.LogInformation($"Response content length: {content.Length}");

            var result = new
            {
                Message = "TLS 1.3 HTTP request completed successfully!",
                RequestUrl = graphUrl,
                StatusCode = response.StatusCode.ToString(),
                //TlsVersion = tlsVersion,
                ResponseHeaders = response.Headers.ToDictionary(h => h.Key, h => string.Join(", ", h.Value)),
                ContentLength = content.Length,
                Timestamp = DateTime.UtcNow
            };
            
            return new OkObjectResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while making TLS 1.3 request");
            return new BadRequestObjectResult(new 
            { 
                Error = "Failed to make TLS 1.3 request", 
                Details = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}