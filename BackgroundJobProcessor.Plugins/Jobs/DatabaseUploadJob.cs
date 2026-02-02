using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Plugins.Jobs;

public class DatabaseUploadJob : IJob
{
    public string JobType => "DatabaseUpload";

    public async Task<JobResult> ExecuteAsync(Job job, CancellationToken cancellationToken, IProgress<double>? progress = null)
    {
        try
        {
            // Simulate database upload
            var totalSteps = 10;
            var dataSize = job.Parameters.TryGetValue("dataSize", out var size) ? Convert.ToInt32(size) : 1000;

            for (int i = 0; i < totalSteps; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                // Simulate upload work
                await Task.Delay(500, cancellationToken);
                
                progress?.Report((i + 1) * 100.0 / totalSteps);
            }

            return new JobResult
            {
                Success = true,
                Result = $"Successfully uploaded {dataSize} records to database"
            };
        }
        catch (Exception ex)
        {
            return new JobResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }
}
