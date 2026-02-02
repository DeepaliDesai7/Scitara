using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Interfaces;

public interface IJobQueue
{
    Task<string> SubmitJobAsync(Job job);
    Task<Job?> GetJobAsync(string jobId);
    Task<List<Job>> ListJobsAsync(JobPriority? priority = null);
    Task<bool> UpdateJobStatusAsync(string jobId, JobStatus status);
    Task<bool> StartJobAsync(string jobId);
    Task<bool> StopJobAsync(string jobId);
    Task<bool> ResumeJobAsync(string jobId);
    Task<QueueConfiguration> GetConfigurationAsync();
    Task UpdateConfigurationAsync(QueueConfiguration configuration);
    Task<Job?> DequeueJobAsync();
    Task EnqueueJobAsync(Job job);
}
