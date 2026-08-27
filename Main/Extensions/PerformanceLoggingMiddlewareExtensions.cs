using Main.Middleware.CustomeMiddlewares;
using Microsoft.AspNetCore.Builder;

namespace Main.Extensions;

public static class PerformanceLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UsePerformanceLogging(this IApplicationBuilder app)
    {
        return app.UseMiddleware<PerformanceLoggingMiddleware>();
    }
}