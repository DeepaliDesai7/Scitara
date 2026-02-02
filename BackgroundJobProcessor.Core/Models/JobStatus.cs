namespace BackgroundJobProcessor.Core.Models;

public enum JobStatus
{
    Pending = 0,
    Queued = 1,
    Running = 2,
    Completed = 3,
    Failed = 4,
    Cancelled = 5,
    Suspended = 6,
    DeadLetter = 7
}
