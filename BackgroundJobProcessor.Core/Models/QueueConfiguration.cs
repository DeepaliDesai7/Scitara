namespace BackgroundJobProcessor.Core.Models;

public class QueueConfiguration
{
    public int MaxConcurrentJobs { get; set; } = 5;
    public int MaxJobDurationMinutes { get; set; } = 60;
    public int DefaultMaxRetries { get; set; } = 3;
    public int FairnessWindowSize { get; set; } = 10; // Number of jobs to process before checking lower priorities
}
