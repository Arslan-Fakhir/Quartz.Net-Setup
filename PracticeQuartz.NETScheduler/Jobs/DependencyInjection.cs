using Quartz;

namespace PracticeQuartz.NETScheduler.Jobs
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddQuartz(options =>
            {
                options.UseMicrosoftDependencyInjectionJobFactory();
                options.UsePersistentStore(storeOptions =>
                {
                    storeOptions.UseProperties = true;
                    // Adjust the following line with your actual connection string
                    storeOptions.UseMySql("server= ;port= ;database= ;user= ;password= ;Allow User Variables=True");
                    storeOptions.UseSystemTextJsonSerializer();
                    storeOptions.PerformSchemaValidation = true;
                });

                // alternatively you can add jobs and triggers in code like this:
                
                /*var jobKey = JobKey.Create(nameof(LoggingBackgroundJob));

                options.AddJob<LoggingBackgroundJob>(jobKey) // Register the job with the job key
                .AddTrigger(trigger =>
                    trigger
                        .ForJob(jobKey)
                        .WithSimpleSchedule(schedule =>
                            schedule.WithIntervalInSeconds(5)
                                .RepeatForever()));*/

                /* Note: There is no issue in adding job and trigger in same file but,
                         it is always better to create seperate job and jobSetup file. */
            });

            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true; // Optional: Wait for jobs to complete on shutdown
            });

            services.ConfigureOptions<LoggingBackgroundJobSetup>(); // Register the job setup class


        }
    }
}
