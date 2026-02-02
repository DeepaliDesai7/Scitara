using System.Text.Json.Serialization;

namespace BackgroundJobProcessor.Core.Models;

public class Job
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty;
    public JobPriority Priority { get; set; } = JobPriority.Medium;
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int RetryCount { get; set; } = 0;
    public int MaxRetries { get; set; } = 3;
    public string? ErrorMessage { get; set; }
    public double? Progress { get; set; }
    public string? Result { get; set; }
    
    [JsonIgnore]
    public CancellationTokenSource? CancellationTokenSource { get; set; }
}
