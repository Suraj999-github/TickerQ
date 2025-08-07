using TickerQDemo.Migrations;

namespace TickerQDemo.Jobs
{
    public class LoggingJob : InitTickerQStore
    {
        private readonly ILogger<LoggingJob> _logger;

        public LoggingJob(ILogger<LoggingJob> logger)
        {
            _logger = logger;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("LoggingJob executed at {time}", DateTime.Now);
            await Task.CompletedTask;
        }
    }
}
