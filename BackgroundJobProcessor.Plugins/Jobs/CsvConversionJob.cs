using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Plugins.Jobs;

public class CsvConversionJob : IJob
{
    public string JobType => "CsvConversion";

    public async Task<JobResult> ExecuteAsync(Job job, CancellationToken cancellationToken, IProgress<double>? progress = null)
    {
        try
        {
            var sourceFormat = job.Parameters.TryGetValue("sourceFormat", out var format) ? format.ToString() : "JSON";
            var targetFormat = job.Parameters.TryGetValue("targetFormat", out var target) ? target.ToString() : "CSV";
            var rows = job.Parameters.TryGetValue("rows", out var r) ? Convert.ToInt32(r) : 100;

            var totalSteps = 20;
            for (int i = 0; i < totalSteps; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                // Simulate conversion work
                await Task.Delay(300, cancellationToken);
                
                progress?.Report((i + 1) * 100.0 / totalSteps);
            }

            return new JobResult
            {
                Success = true,
                Result = $"Successfully converted {rows} rows from {sourceFormat} to {targetFormat}"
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
