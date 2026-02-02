using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Services;

public class JobProcessor
{
    private readonly IJobQueue _jobQueue;
    private readonly IJobPluginLoader _pluginLoader;
    private readonly SemaphoreSlim _concurrencySemaphore;
    private readonly QueueConfiguration _configuration;
    private readonly IJobEventPublisher? _eventPublisher;

    public JobProcessor(
        IJobQueue jobQueue,
        IJobPluginLoader pluginLoader,
        QueueConfiguration configuration,
        IJobEventPublisher? eventPublisher = null)
    {
        _jobQueue = jobQueue;
        _pluginLoader = pluginLoader;
        _configuration = configuration;
        _eventPublisher = eventPublisher;
        _concurrencySemaphore = new SemaphoreSlim(configuration.MaxConcurrentJobs, configuration.MaxConcurrentJobs);
    }

    public async Task ProcessJobAsync(Job job)
    {
        await _concurrencySemaphore.WaitAsync();
        try
        {
            var plugin = _pluginLoader.LoadPlugin(job.Type);
            if (plugin == null)
            {
                await HandleJobFailure(job, $"Job type '{job.Type}' not found");
                return;
            }

            var progress = new Progress<double>(p =>
            {
                job.Progress = p;
                _ = _jobQueue.UpdateJobStatusAsync(job.Id, job.Status);
                _eventPublisher?.PublishJobUpdate(job);
            });

            var cts = job.CancellationTokenSource ?? new CancellationTokenSource();
            var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token);
            timeoutCts.CancelAfter(TimeSpan.FromMinutes(_configuration.MaxJobDurationMinutes));

            try
            {
                _eventPublisher?.PublishJobUpdate(job);
                var result = await plugin.ExecuteAsync(job, timeoutCts.Token, progress);

                if (result.Success)
                {
                    job.Status = JobStatus.Completed;
                    job.Result = result.Result;
                    job.CompletedAt = DateTime.UtcNow;
                    job.Progress = 100;
                }
                else
                {
                    await HandleJobFailure(job, result.ErrorMessage ?? "Job execution failed");
                }
            }
            catch (OperationCanceledException)
            {
                if (cts.Token.IsCancellationRequested)
                {
                    job.Status = JobStatus.Cancelled;
                }
                else
                {
                    await HandleJobFailure(job, "Job execution timed out");
                }
            }
            catch (Exception ex)
            {
                await HandleJobFailure(job, ex.Message);
            }
            finally
            {
                job.CompletedAt = DateTime.UtcNow;
                await _jobQueue.UpdateJobStatusAsync(job.Id, job.Status);
                _eventPublisher?.PublishJobUpdate(job);
                if (_jobQueue is JobQueue queue)
                {
                    queue.MarkJobCompleted(job.Id);
                }
            }
        }
        finally
        {
            _concurrencySemaphore.Release();
        }
    }

    private async Task HandleJobFailure(Job job, string errorMessage)
    {
        job.RetryCount++;
        job.ErrorMessage = errorMessage;

        if (job.RetryCount >= job.MaxRetries)
        {
            job.Status = JobStatus.DeadLetter;
            _eventPublisher?.PublishJobUpdate(job);
        }
        else
        {
            job.Status = JobStatus.Queued;
            await _jobQueue.EnqueueJobAsync(job);
            _eventPublisher?.PublishJobUpdate(job);
        }

        await _jobQueue.UpdateJobStatusAsync(job.Id, job.Status);
    }
}
