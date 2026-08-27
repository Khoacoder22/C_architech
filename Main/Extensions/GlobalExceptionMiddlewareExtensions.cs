using APIProject.Middleware.CustomMiddlewares;
using Microsoft.AspNetCore.Builder;

namespace Main.Extensions;

public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}