var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevOpsDemo.Api v1");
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
