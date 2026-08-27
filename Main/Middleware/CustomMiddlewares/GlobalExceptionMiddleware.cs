using Main.Middleware.Excepions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace APIProject.Middleware.CustomMiddlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    //catch all exception in the middleware 
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // allow to go another middle 
            await _next(context);
        }
        catch (BadRequestException ex)
        {
            _logger.LogWarning("Validation/Business Error: {Message}", ex.Message);
            await WriteResponseAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex) {  // 500 from system
            _logger.LogError(ex, "Unhandled Exception: {Message}", ex.Message);
            var details = _env.IsDevelopment() ? ex.Message : null; //check the environment is running or not 
            await WriteResponseAsync(context, HttpStatusCode.InternalServerError, "Error system.", details);
        }
    }

    private static Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, string message, string? details = null) // writing Response status fucntion
    {
        context.Response.ContentType = "application/json"; // alert to return json 
        context.Response.StatusCode = (int)statusCode; //set status code 

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = message,
            Details = details
        };

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response, options)); // covert json to client 
    }
}