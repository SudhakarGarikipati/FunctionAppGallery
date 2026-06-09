using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionAppGallery;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("GetUserInfo")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get",Route ="users/{id}")] HttpRequest req, int id)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        if (id == 1)
        {
            _logger.LogInformation(req.QueryString.ToString());
            return new OkObjectResult("Welcome to Azure Functions! Sudhakar Garikipati.");
        }
        else
        {
            return new NotFoundObjectResult("User not found.");
        }
    }
}