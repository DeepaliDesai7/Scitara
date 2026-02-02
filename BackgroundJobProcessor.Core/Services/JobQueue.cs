using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Services;

public class JobQueue : IJobQueue
{
    private readonly IJobStorage _storage;
    private readonly SemaphoreSlim _queueLock = new(1, 1);
    private readonly Dictionary<JobPriority, Queue<Job>> _priorityQueues = new();
    private readonly Dictionary<string, Job> _activeJobs = new();
    private QueueConfiguration _configuration;
    private int _fairnessCounter = 0;

    public JobQueue(IJobStorage storage)
    {
        _storage = storage;
        _priorityQueues[JobPriority.High] = new Queue<Job>();
        _priorityQueues[JobPriority.Medium] = new Queue<Job>();
        _priorityQueues[JobPriority.Low] = new Queue<Job>();
        _configuration = new QueueConfiguration();
        _ = LoadConfigurationAsync();
    }

    private async Task LoadConfigurationAsync()
    {
        _configuration = await _storage.GetConfigurationAsync();
    }

    public async Task<string> SubmitJobAsync(Job job)
    {
        job.Status = JobStatus.Queued;
        job.CreatedAt = DateTime.UtcNow;
        await _storage.SaveJobAsync(job);
        await EnqueueJobAsync(job);
        return job.Id;
    }

    public async Task<Job?> GetJobAsync(string jobId)
    {
        var job = await _storage.GetJobAsync(jobId);
        return job;
    }

    public async Task<List<Job>> ListJobsAsync(JobPriority? priority = null)
    {
        var allJobs = await _storage.GetAllJobsAsync();
        if (priority.HasValue)
        {
            return allJobs.Where(j => j.Priority == priority.Value).ToList();
        }
        return allJobs;
    }

    public async Task<bool> UpdateJobStatusAsync(string jobId, JobStatus status)
    {
        var job = await _storage.GetJobAsync(jobId);
        if (job == null) return false;

        job.Status = status;
        await _storage.SaveJobAsync(job);
        return true;
    }

    public async Task<bool> StartJobAsync(string jobId)
    {
        var job = await _storage.GetJobAsync(jobId);
        if (job == null) return false;

        if (job.Status == JobStatus.Suspended || job.Status == JobStatus.Pending)
        {
            job.Status = JobStatus.Queued;
            await _storage.SaveJobAsync(job);
            await EnqueueJobAsync(job);
            return true;
        }
        return false;
    }

    public async Task<bool> StopJobAsync(string jobId)
    {
        var job = await _storage.GetJobAsync(jobId);
        if (job == null) return false;

        if (job.Status == JobStatus.Running)
        {
            job.CancellationTokenSource?.Cancel();
            job.Status = JobStatus.Cancelled;
            job.CompletedAt = DateTime.UtcNow;
            await _storage.SaveJobAsync(job);
            _activeJobs.Remove(jobId);
            return true;
        }
        return false;
    }

    public async Task<bool> ResumeJobAsync(string jobId)
    {
        return await StartJobAsync(jobId);
    }

    public async Task<QueueConfiguration> GetConfigurationAsync()
    {
        return await _storage.GetConfigurationAsync();
    }

    public async Task UpdateConfigurationAsync(QueueConfiguration configuration)
    {
        await _storage.SaveConfigurationAsync(configuration);
        _configuration = configuration;
    }

    public async Task<Job?> DequeueJobAsync()
    {
        await _queueLock.WaitAsync();
        try
        {
            await LoadConfigurationAsync();
            
            // Fairness algorithm: process jobs based on priority but ensure lower priority jobs get attention
            Job? job = null;
            
            if (_fairnessCounter >= _configuration.FairnessWindowSize)
            {
                // Check lower priorities
                if (_priorityQueues[JobPriority.Medium].Count > 0)
                {
                    job = _priorityQueues[JobPriority.Medium].Dequeue();
                    _fairnessCounter = 0;
                }
                else if (_priorityQueues[JobPriority.Low].Count > 0)
                {
                    job = _priorityQueues[JobPriority.Low].Dequeue();
                    _fairnessCounter = 0;
                }
            }

            // If no lower priority job, check high priority
            if (job == null)
            {
                if (_priorityQueues[JobPriority.High].Count > 0)
                {
                    job = _priorityQueues[JobPriority.High].Dequeue();
                    _fairnessCounter++;
                }
                else if (_priorityQueues[JobPriority.Medium].Count > 0)
                {
                    job = _priorityQueues[JobPriority.Medium].Dequeue();
                    _fairnessCounter++;
                }
                else if (_priorityQueues[JobPriority.Low].Count > 0)
                {
                    job = _priorityQueues[JobPriority.Low].Dequeue();
                    _fairnessCounter++;
                }
            }

            if (job != null)
            {
                job.Status = JobStatus.Running;
                job.StartedAt = DateTime.UtcNow;
                job.CancellationTokenSource = new CancellationTokenSource();
                await _storage.SaveJobAsync(job);
                _activeJobs[job.Id] = job;
            }

            return job;
        }
        finally
        {
            _queueLock.Release();
        }
    }

    public async Task EnqueueJobAsync(Job job)
    {
        await _queueLock.WaitAsync();
        try
        {
            _priorityQueues[job.Priority].Enqueue(job);
        }
        finally
        {
            _queueLock.Release();
        }
    }

    public void MarkJobCompleted(string jobId)
    {
        _activeJobs.Remove(jobId);
    }
}
