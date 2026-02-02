using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Plugins.Jobs;

public class PdfGenerationJob : IJob
{
    public string JobType => "PdfGeneration";

    public async Task<JobResult> ExecuteAsync(Job job, CancellationToken cancellationToken, IProgress<double>? progress = null)
    {
        try
        {
            var documentType = job.Parameters.TryGetValue("documentType", out var type) ? type.ToString() : "Report";
            var pages = job.Parameters.TryGetValue("pages", out var p) ? Convert.ToInt32(p) : 10;

            var totalSteps = 15;
            for (int i = 0; i < totalSteps; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                // Simulate PDF generation work
                await Task.Delay(400, cancellationToken);
                
                progress?.Report((i + 1) * 100.0 / totalSteps);
            }

            var outputPath = Path.Combine("Output", $"document_{job.Id}.pdf");
            Directory.CreateDirectory("Output");

            return new JobResult
            {
                Success = true,
                Result = $"Successfully generated {documentType} PDF with {pages} pages at {outputPath}"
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
