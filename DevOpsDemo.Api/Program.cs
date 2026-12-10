var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "DevOpsDemo.Api v1");
    options.RoutePrefix = "swagger"; // Accessible at https://<openshift-route>/swagger
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 4. Keep /healthz as a lightweight Minimal API probe
app.MapGet("/healthz", () => Results.Ok(new
{
    status = "Healthy",
    checkedAt = DateTime.UtcNow
}))
.WithName("HealthCheck");

app.Run();
