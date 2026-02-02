using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackgroundJobProcessor.Service.Controllers;

[ApiController]
[Route("configuration")]
public class ConfigurationController : ControllerBase
{
    private readonly IJobQueue _jobQueue;
    private readonly ILogger<ConfigurationController> _logger;

    public ConfigurationController(IJobQueue jobQueue, ILogger<ConfigurationController> logger)
    {
        _jobQueue = jobQueue;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetConfiguration()
    {
        try
        {
            var config = await _jobQueue.GetConfigurationAsync();
            return Ok(config);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting configuration");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPut]
    public async Task<IActionResult> UpdateConfiguration([FromBody] QueueConfiguration configuration)
    {
        try
        {
            await _jobQueue.UpdateConfigurationAsync(configuration);
            return Ok(new { Message = "Configuration updated" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating configuration");
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}
