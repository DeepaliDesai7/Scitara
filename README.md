# Background Job Processing System

A scalable background job processing system built with .NET 9 and React, supporting job scheduling, retry mechanisms, priority queues, and real-time status updates via WebSockets.

## Architecture

The solution follows clean architecture principles with the following projects:

- **BackgroundJobProcessor.Core**: Core domain models, interfaces, and services
- **BackgroundJobProcessor.Plugins**: Plugin-based job implementations
- **BackgroundJobProcessor.Service**: Windows Service hosting REST API and job processing
- **BackgroundJobProcessor.Api**: Standalone API (optional, for development)
- **frontend**: React web UI for job management

## Features

### Part A (Mandatory)
- ✅ Windows Service hosting REST API
- ✅ Job queue management with concurrent execution
- ✅ REST API endpoints for job submission and management
- ✅ Configuration management
- ✅ React web UI for job management

### Part B (Good to Have)
- ✅ Job priority system (High, Medium, Low)
- ✅ Fairness algorithm for lower priority jobs
- ✅ Error handling and retry mechanism
- ✅ Dead Letter Queue for failed jobs
- ✅ Plugin-based job type system

### Part C (Nice to Have)
- ✅ Real-time job updates via WebSockets (SignalR)
- ✅ Live job status streaming
- ✅ React UI with real-time updates

## Prerequisites

- .NET 9.0 SDK
- Node.js 20+ and npm
- Windows OS (for Windows Service)

## Installation

### Backend

1. Restore NuGet packages:
```bash
dotnet restore
```

2. Build the solution:
```bash
dotnet build
```

### Frontend

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

## Running the Application

### Backend Service (Windows Service)

The service hosts both the REST API and job processing:

```bash
cd BackgroundJobProcessor.Service
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:7000

### Frontend

```bash
cd frontend
npm run dev
```

The React app will be available at http://localhost:5173

## API Endpoints

### Job Management
- `POST /submit` - Submit a new job
- `GET /list` - List all jobs
- `GET /list/{priority}` - List jobs by priority (High, Medium, Low)
- `GET /status/{jobId}` - Get job status
- `POST /status/{jobId}/start` - Start a job
- `POST /status/{jobId}/stop` - Stop a job
- `POST /status/{jobId}/resume` - Resume a job

### Configuration
- `GET /configuration` - Get queue configuration
- `PUT /configuration` - Update queue configuration

### WebSocket
- `WS /hubs/jobs` - SignalR hub for real-time updates

## Job Types

The system includes three sample job types:

1. **DatabaseUpload**: Simulates database upload operations
2. **CsvConversion**: Simulates CSV conversion operations
3. **PdfGeneration**: Simulates PDF generation operations

## Configuration

Queue configuration can be managed via the API or UI:

- **MaxConcurrentJobs**: Maximum number of jobs running simultaneously (default: 5)
- **MaxJobDurationMinutes**: Maximum duration for a job (default: 60)
- **DefaultMaxRetries**: Default retry count for failed jobs (default: 3)
- **FairnessWindowSize**: Number of jobs to process before checking lower priorities (default: 10)

## Data Storage

Jobs and configuration are stored in JSON files in the `Data` directory:
- `Data/jobs.json` - Job storage
- `Data/config.json` - Configuration storage

## Plugin System

New job types can be added by implementing the `IJob` interface:

```csharp
public class MyCustomJob : IJob
{
    public string JobType => "MyCustomJob";
    
    public async Task<JobResult> ExecuteAsync(Job job, CancellationToken cancellationToken, IProgress<double>? progress = null)
    {
        // Your job logic here
        return new JobResult { Success = true, Result = "Job completed" };
    }
}
```

Register the plugin in `Program.cs`:
```csharp
pluginLoader.RegisterPlugin(new MyCustomJob());
```

## Project Structure

```
BackgroundJobProcessor/
├── BackgroundJobProcessor.Core/
│   ├── Models/          # Domain models
│   ├── Interfaces/      # Core interfaces
│   └── Services/        # Core services
├── BackgroundJobProcessor.Plugins/
│   └── Jobs/           # Job implementations
├── BackgroundJobProcessor.Service/
│   ├── Controllers/    # REST API controllers
│   ├── Hubs/           # SignalR hubs
│   └── Services/       # Service implementations
├── BackgroundJobProcessor.Api/  # Optional standalone API
└── frontend/           # React UI
```

## License

This project is provided as-is for demonstration purposes.
# Scitara
