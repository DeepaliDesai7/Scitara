using BackgroundJobProcessor.Core.Interfaces;

namespace BackgroundJobProcessor.Core.Services;

public class JobPluginLoader : IJobPluginLoader
{
    private readonly Dictionary<string, IJob> _plugins = new();

    public IJob? LoadPlugin(string jobType)
    {
        return _plugins.TryGetValue(jobType, out var plugin) ? plugin : null;
    }

    public void RegisterPlugin(IJob job)
    {
        _plugins[job.JobType] = job;
    }

    public List<string> GetAvailableJobTypes()
    {
        return _plugins.Keys.ToList();
    }
}
