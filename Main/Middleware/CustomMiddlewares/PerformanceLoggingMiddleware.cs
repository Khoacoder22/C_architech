using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Main.Middleware.CustomeMiddlewares;

public class PerformanceLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceLoggingMiddleware> _logger;

    public PerformanceLoggingMiddleware(RequestDelegate next, ILogger<PerformanceLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    //timing each performance loggin middleware finishing response and request 
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            timer.Stop();
            var elapsedMs = timer.ElapsedMilliseconds;

            //Custom Header (measure ms)
            context.Response.Headers["X-Response-Time-ms"] = elapsedMs.ToString();

            return Task.CompletedTask;
        });

        await _next(context); // move next to the controller 

        timer.Stop();
        _logger.LogInformation("HTTP {Method} {Path} responded {StatusCode} in {Elapsed} ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, timer.ElapsedMilliseconds);
    }


}