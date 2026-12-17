
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Academic Agent API",
        Version = "v1",
        Description = "Mock API Server for Academic Agent University System"
    });
});

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.MapGet("/", () => new
{
    message = "Welcome to Academic Agent API",
    documentation = "/swagger"
});

app.Run();
