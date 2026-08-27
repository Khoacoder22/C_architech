using System.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Main.Middleware.CustomeMiddlewares;

public class SwaggerAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public SwaggerAuthMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Chỉ chặn các request đi vào đường dẫn /swagger
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            string authHeader = context.Request.Headers["Authorization"]!;
            if (authHeader != null && authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                var headerValue = AuthenticationHeaderValue.Parse(authHeader);
                var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(headerValue.Parameter ?? "")).Split(':', 2);

                var username = credentials[0];
                var password = credentials.Length > 1 ? credentials[1] : string.Empty;

                var expectedUser = _config["SwaggerAuth:Username"] ?? "admin";
                var expectedPass = _config["SwaggerAuth:Password"] ?? "admin";

                if (username == expectedUser && password == expectedPass)
                {
                    await _next(context);
                    return;
                }
            }

            // Trả về header yêu cầu trình duyệt hiển thị pop-up đăng nhập
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            return;
        }

        await _next(context);
    }
}