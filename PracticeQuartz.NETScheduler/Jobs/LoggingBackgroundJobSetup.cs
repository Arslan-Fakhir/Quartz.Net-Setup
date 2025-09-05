using Microsoft.Extensions.Options;
using Quartz;

namespace PracticeQuartz.NETScheduler.Jobs
{
    public class LoggingBackgroundJobSetup : IConfigureOptions<QuartzOptions>
    {
        public void Configure(QuartzOptions options)
        {
            // Define a unique job key
            var jobKey = new JobKey(nameof(LoggingBackgroundJobSetup));
            var triggerKey = new TriggerKey($"{nameof(LoggingBackgroundJobSetup)}-trigger");

            // Define the job
            options.AddJob<LoggingBackgroundJob>(jobBuilder =>
                jobBuilder.WithIdentity(jobKey));

            // Define the trigger
            options.AddTrigger(triggerBuilder =>
                triggerBuilder
                    .ForJob(jobKey)
                    .WithIdentity(triggerKey)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInMinutes(1)
                            .RepeatForever()
                    )
            );
        }
    }
}
