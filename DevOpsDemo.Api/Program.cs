using Microsoft.OpenApi; // ?? Add this namespace at the top of Program.cs

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
});

var app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "DevOpsDemo.Api v1");
    options.RoutePrefix = "swagger";
});

app.UseAuthorization();
app.MapControllers();

app.MapGet("/healthz", () => Results.Ok(new
{
    status = "Healthy",
    checkedAt = DateTime.UtcNow
}))
.WithName("HealthCheck");

app.Run();
