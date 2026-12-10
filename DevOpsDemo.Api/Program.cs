using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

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

app.MapGet("/version", () => Results.Ok(new
{
    service = "DevOpsDemo.Api",
    release = "1.0.1"
}))
.WithName("GetVersion");
app.MapGet("/v2/preview", () => Results.Ok(new
{
    version = "2.0.0-alpha",
    feature = "Experimental v2 analytics"
}))
.WithName("GetV2Preview");

app.Run();
