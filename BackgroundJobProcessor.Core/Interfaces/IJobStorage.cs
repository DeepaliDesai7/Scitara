using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Interfaces;

public interface IJobStorage
{
    Task SaveJobAsync(Job job);
    Task<Job?> GetJobAsync(string jobId);
    Task<List<Job>> GetAllJobsAsync();
    Task DeleteJobAsync(string jobId);
    Task SaveConfigurationAsync(QueueConfiguration configuration);
    Task<QueueConfiguration> GetConfigurationAsync();
}
