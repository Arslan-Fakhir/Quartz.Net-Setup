using Quartz;

namespace PracticeQuartz.NETScheduler.Jobs;

[DisallowConcurrentExecution]
public class LoggingBackgroundJob : IJob
{
    private readonly ILogger<LoggingBackgroundJob> _logger;

    public LoggingBackgroundJob(ILogger<LoggingBackgroundJob> logger)
    {
        _logger = logger;
    }

    public Task Execute(IJobExecutionContext context) // Method from IJob interface
    {
        // functionality of the job written in this body
        _logger.LogInformation("{UtcNow}",DateTime.UtcNow);

        return Task.CompletedTask;
    }
}
