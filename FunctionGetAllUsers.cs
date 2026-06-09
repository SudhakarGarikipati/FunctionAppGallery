using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FunctionAppGallery;

public class FunctionGetAllUsers
{
    private readonly ILogger<FunctionGetAllUsers> _logger;
    private readonly IConfiguration _configuration;

    public FunctionGetAllUsers(ILogger<FunctionGetAllUsers> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    [Function("FunctionGetAllUsers")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get",Route = "users")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        Dictionary<int, string> names = new() { { 1, "Sudhakar" }, { 2, "Jyothsna" }, { 3, "Nidheeksha" }, { 4, "Neekshitha" } };
        string nameStr =  string.Join(",", names.Values);
        var cosmosDBConnection = _configuration.GetConnectionString("CosmosDBConnection");
        var azureWebJobsSecretStorageType = Environment.GetEnvironmentVariable("AzureWebJobsSecretStorageType");
        return new OkObjectResult($"Welcome to Azure Functions to {nameStr} , CosmosDBConnection {cosmosDBConnection} and AzureWebJobsSecretStorageType is {azureWebJobsSecretStorageType}");
    }
}