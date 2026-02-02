using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Interfaces;

public interface IJob
{
    string JobType { get; }
    Task<JobResult> ExecuteAsync(Job job, CancellationToken cancellationToken, IProgress<double>? progress = null);
}

public class JobResult
{
    public bool Success { get; set; }
    public string? Result { get; set; }
    public string? ErrorMessage { get; set; }
}
