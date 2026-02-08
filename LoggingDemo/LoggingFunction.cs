using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoggingDemo;

public class LoggingFunction
{
    private readonly ILogger<LoggingFunction> _logger;

    public LoggingFunction(ILogger<LoggingFunction> logger)
    {
        _logger = logger;
    }

    [Function("LoggingFunction")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        // Demonstrate different log levels
        _logger.LogTrace("TRACE: This is a trace message - most detailed log level.");
        _logger.LogDebug("DEBUG: This is a debug message - useful for debugging.");
        _logger.LogInformation("INFO: HTTP trigger function received a request.");
        _logger.LogWarning("WARNING: This is a warning message - potential issues.");
        
        // Get query parameters
        string? name = req.Query["name"];
        
        if (string.IsNullOrEmpty(name))
        {
            _logger.LogInformation("No name parameter provided, using default.");
            name = "Guest";
        }
        else
        {
            // Structured logging with parameters
            _logger.LogInformation("Processing request for user: {UserName}", name);
        }

        // Demonstrate error logging (conditional)
        if (name.Equals("error", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogError("ERROR: Simulated error for user: {UserName}", name);
            return new BadRequestObjectResult(new 
            { 
                error = "Simulated error occurred",
                timestamp = DateTime.UtcNow
            });
        }

        // Demonstrate critical logging (conditional)
        if (name.Equals("critical", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogCritical("CRITICAL: Simulated critical error for user: {UserName}", name);
            return new ObjectResult(new 
            { 
                error = "Critical system error",
                timestamp = DateTime.UtcNow
            }) { StatusCode = 500 };
        }

        // Log structured data
        var response = new 
        { 
            message = $"Hello, {name}! Welcome to Azure Functions with ILogger.",
            timestamp = DateTime.UtcNow,
            requestMethod = req.Method
        };

        _logger.LogInformation("Successfully processed request for {UserName} at {Timestamp}", 
            name, response.timestamp);

        return new OkObjectResult(response);
    }
}
