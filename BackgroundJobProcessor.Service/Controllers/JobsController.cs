using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackgroundJobProcessor.Service.Controllers;

[ApiController]
[Route("")]
public class JobsController : ControllerBase
{
    private readonly IJobQueue _jobQueue;
    private readonly ILogger<JobsController> _logger;

    public JobsController(IJobQueue jobQueue, ILogger<JobsController> logger)
    {
        _jobQueue = jobQueue;
        _logger = logger;
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitJob([FromBody] SubmitJobRequest request)
    {
        try
        {
            var job = new Job
            {
                Type = request.Type,
                Priority = request.Priority,
                Parameters = request.Parameters ?? new Dictionary<string, object>(),
                MaxRetries = request.MaxRetries ?? 3
            };

            var jobId = await _jobQueue.SubmitJobAsync(job);
            return Ok(new { JobId = jobId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting job");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("list")]
    [HttpGet("list/{priority?}")]
    public async Task<IActionResult> ListJobs(JobPriority? priority = null)
    {
        try
        {
            var jobs = await _jobQueue.ListJobsAsync(priority);
            return Ok(jobs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing jobs");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("status/{jobId}")]
    public async Task<IActionResult> GetJobStatus(string jobId)
    {
        try
        {
            var job = await _jobQueue.GetJobAsync(jobId);
            if (job == null)
            {
                return NotFound(new { Error = "Job not found" });
            }
            return Ok(job);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting job status");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("status/{jobId}/start")]
    public async Task<IActionResult> StartJob(string jobId)
    {
        try
        {
            var result = await _jobQueue.StartJobAsync(jobId);
            if (!result)
            {
                return BadRequest(new { Error = "Job cannot be started" });
            }
            return Ok(new { Message = "Job started" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting job");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("status/{jobId}/stop")]
    public async Task<IActionResult> StopJob(string jobId)
    {
        try
        {
            var result = await _jobQueue.StopJobAsync(jobId);
            if (!result)
            {
                return BadRequest(new { Error = "Job cannot be stopped" });
            }
            return Ok(new { Message = "Job stopped" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping job");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("status/{jobId}/resume")]
    public async Task<IActionResult> ResumeJob(string jobId)
    {
        try
        {
            var result = await _jobQueue.ResumeJobAsync(jobId);
            if (!result)
            {
                return BadRequest(new { Error = "Job cannot be resumed" });
            }
            return Ok(new { Message = "Job resumed" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resuming job");
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public class SubmitJobRequest
{
    public string Type { get; set; } = string.Empty;
    public JobPriority Priority { get; set; } = JobPriority.Medium;
    public Dictionary<string, object>? Parameters { get; set; }
    public int? MaxRetries { get; set; }
}
