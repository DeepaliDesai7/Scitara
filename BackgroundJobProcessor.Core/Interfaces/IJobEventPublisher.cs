using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Interfaces;

public interface IJobEventPublisher
{
    void PublishJobUpdate(Job job);
    void PublishJobLog(string jobId, string logMessage);
}
