using BackgroundJobProcessor.Core.Interfaces;

namespace BackgroundJobProcessor.Core.Interfaces;

public interface IJobPluginLoader
{
    IJob? LoadPlugin(string jobType);
    void RegisterPlugin(IJob job);
    List<string> GetAvailableJobTypes();
}
