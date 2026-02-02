using System.Text.Json;
using BackgroundJobProcessor.Core.Interfaces;
using BackgroundJobProcessor.Core.Models;

namespace BackgroundJobProcessor.Core.Services;

public class JsonFileStorage : IJobStorage
{
    private readonly string _jobsFilePath;
    private readonly string _configFilePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public JsonFileStorage(string dataDirectory = "Data")
    {
        if (!Directory.Exists(dataDirectory))
        {
            Directory.CreateDirectory(dataDirectory);
        }

        _jobsFilePath = Path.Combine(dataDirectory, "jobs.json");
        _configFilePath = Path.Combine(dataDirectory, "config.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task SaveJobAsync(Job job)
    {
        await _fileLock.WaitAsync();
        try
        {
            var jobs = await GetAllJobsAsync();
            var existingIndex = jobs.FindIndex(j => j.Id == job.Id);
            if (existingIndex >= 0)
            {
                jobs[existingIndex] = job;
            }
            else
            {
                jobs.Add(job);
            }

            var json = JsonSerializer.Serialize(jobs, _jsonOptions);
            await File.WriteAllTextAsync(_jobsFilePath, json);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<Job?> GetJobAsync(string jobId)
    {
        var jobs = await GetAllJobsAsync();
        return jobs.FirstOrDefault(j => j.Id == jobId);
    }

    public async Task<List<Job>> GetAllJobsAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            if (!File.Exists(_jobsFilePath))
            {
                return new List<Job>();
            }

            var json = await File.ReadAllTextAsync(_jobsFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Job>();
            }

            var jobs = JsonSerializer.Deserialize<List<Job>>(json, _jsonOptions);
            return jobs ?? new List<Job>();
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task DeleteJobAsync(string jobId)
    {
        await _fileLock.WaitAsync();
        try
        {
            var jobs = await GetAllJobsAsync();
            jobs.RemoveAll(j => j.Id == jobId);
            var json = JsonSerializer.Serialize(jobs, _jsonOptions);
            await File.WriteAllTextAsync(_jobsFilePath, json);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task SaveConfigurationAsync(QueueConfiguration configuration)
    {
        await _fileLock.WaitAsync();
        try
        {
            var json = JsonSerializer.Serialize(configuration, _jsonOptions);
            await File.WriteAllTextAsync(_configFilePath, json);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<QueueConfiguration> GetConfigurationAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            if (!File.Exists(_configFilePath))
            {
                var defaultConfig = new QueueConfiguration();
                await SaveConfigurationAsync(defaultConfig);
                return defaultConfig;
            }

            var json = await File.ReadAllTextAsync(_configFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new QueueConfiguration();
            }

            var config = JsonSerializer.Deserialize<QueueConfiguration>(json, _jsonOptions);
            return config ?? new QueueConfiguration();
        }
        finally
        {
            _fileLock.Release();
        }
    }
}
