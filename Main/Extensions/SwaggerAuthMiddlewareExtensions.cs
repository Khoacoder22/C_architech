using Main.Middleware.CustomeMiddlewares;
using Microsoft.AspNetCore.Builder;

namespace Main.Extensions;

public static class SwaggerAuthMiddlewareExtensions
{
    public static IApplicationBuilder UseSwaggerAuth(this IApplicationBuilder app)
    {
        return app.UseMiddleware<SwaggerAuthMiddleware>();
    }
}