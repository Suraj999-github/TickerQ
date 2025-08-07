using TickerQ.Utilities.Base;

namespace TickerQDemo.Jobs
{
    public class MyJobs
    {
        private readonly ILogger<MyJobs> _logger;

        public MyJobs(ILogger<MyJobs> logger)
        {
            _logger = logger;
        }

        [TickerFunction("CleanUpLogs")]
        public void CleanUpLogs()
        {
            _logger.LogInformation("Cleaning up logs");
        }
    }
}
