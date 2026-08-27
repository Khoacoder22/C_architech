using Main.Extension;
using Main.Extensions;
using Main.Middleware.Excepions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register Services
builder.Services.AddControllers();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Customer middleware in first pipeline
app.UseGlobalExceptionHandler();

// loggin for reponse performance 
app.UsePerformanceLogging();

// 3. Swagger & HTTPS Redirection
app.UseHttpsRedirection();
app.UseSwaggerAuth();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1");
    c.RoutePrefix = "swagger"; 
});

//setiing cors 
app.UseCors("DefaultCorsPolicy");

// 4. Routing & Controllers
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();