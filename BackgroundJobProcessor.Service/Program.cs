using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Services;
using BackgroundJobProcessor.Plugins.Jobs;
using BackgroundJobProcessor.Service;
using BackgroundJobProcessor.Service.Hubs;
using BackgroundJobProcessor.Service.Services;
using Microsoft.OpenApi;
// With this corrected line:
using Swashbuckle.AspNetCore.Swagger; // Corrected using directive
using Swashbuckle.AspNetCore.SwaggerUI; // Add this using directive


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// Ensure the Swashbuckle.AspNetCore package is installed in your project
// You can install it via NuGet Package Manager or by running the following command:
// dotnet add package Swashbuckle.AspNetCore

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Background Job Processor API", Version = "v1" });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// SignalR
builder.Services.AddSignalR();

// Register core services
builder.Services.AddSingleton<IJobStorage, JsonFileStorage>();
builder.Services.AddSingleton<IJobQueue, JobQueue>();
builder.Services.AddSingleton<IJobPluginLoader, JobPluginLoader>();
builder.Services.AddSingleton<IJobEventPublisher, SignalRJobEventPublisher>();

// Register job plugins
var pluginLoader = new JobPluginLoader();
pluginLoader.RegisterPlugin(new DatabaseUploadJob());
pluginLoader.RegisterPlugin(new CsvConversionJob());
pluginLoader.RegisterPlugin(new PdfGenerationJob());
builder.Services.AddSingleton<IJobPluginLoader>(pluginLoader);

// Register worker
builder.Services.AddHostedService<JobProcessorWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // This line now works because the required using directives are added
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<JobHub>("/hubs/jobs");

app.Run();
