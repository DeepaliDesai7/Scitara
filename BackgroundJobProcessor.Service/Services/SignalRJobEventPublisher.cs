using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;
using BackgroundJobProcessor.Service.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace BackgroundJobProcessor.Service.Services;

public class SignalRJobEventPublisher : IJobEventPublisher
{
    private readonly IHubContext<JobHub> _hubContext;
    private readonly ILogger<SignalRJobEventPublisher> _logger;

    public SignalRJobEventPublisher(IHubContext<JobHub> hubContext, ILogger<SignalRJobEventPublisher> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public void PublishJobUpdate(Job job)
    {
        try
        {
            _hubContext.Clients.All.SendAsync("JobUpdate", job);
            _hubContext.Clients.Group($"job-{job.Id}").SendAsync("JobUpdate", job);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing job update");
        }
    }

    public void PublishJobLog(string jobId, string logMessage)
    {
        try
        {
            _hubContext.Clients.Group($"job-{jobId}").SendAsync("JobLog", jobId, logMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing job log");
        }
    }
}
