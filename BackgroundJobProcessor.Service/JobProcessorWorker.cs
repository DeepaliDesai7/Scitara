using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;
using BackgroundJobProcessor.Core.Services;

namespace BackgroundJobProcessor.Service;

public class JobProcessorWorker : BackgroundService
{
    private readonly IJobQueue _jobQueue;
    private readonly IJobPluginLoader _pluginLoader;
    private readonly IJobStorage _storage;
    private readonly ILogger<JobProcessorWorker> _logger;
    private readonly IJobEventPublisher? _eventPublisher;
    private QueueConfiguration _configuration;

    public JobProcessorWorker(
        IJobQueue jobQueue,
        IJobPluginLoader pluginLoader,
        IJobStorage storage,
        ILogger<JobProcessorWorker> logger,
        IJobEventPublisher? eventPublisher = null)
    {
        _jobQueue = jobQueue;
        _pluginLoader = pluginLoader;
        _storage = storage;
        _logger = logger;
        _eventPublisher = eventPublisher;
        _configuration = new QueueConfiguration();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Job Processor Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _configuration = await _jobQueue.GetConfigurationAsync();
                var job = await _jobQueue.DequeueJobAsync();

                if (job != null)
                {
                    _logger.LogInformation("Processing job {JobId} of type {JobType}", job.Id, job.Type);
                    
                    var processor = new JobProcessor(_jobQueue, _pluginLoader, _configuration, _eventPublisher);
                    _ = Task.Run(async () => await processor.ProcessJobAsync(job), stoppingToken);
                }
                else
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in job processor worker");
                await Task.Delay(5000, stoppingToken);
            }
        }

        _logger.LogInformation("Job Processor Worker stopped");
    }
}
