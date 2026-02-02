using BackgroundJobProcessor.Api.Hubs;
using BackgroundJobProcessor.Api.Services;
using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Services;
using BackgroundJobProcessor.Plugins.Jobs;
// Ensure this is present

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Requires Swashbuckle.AspNetCore NuGet package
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

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Requires Swashbuckle.AspNetCore NuGet package
    //app.use();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<JobHub>("/hubs/jobs");

app.Run();
