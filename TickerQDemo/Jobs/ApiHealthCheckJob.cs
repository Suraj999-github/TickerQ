using TickerQDemo.Migrations;
namespace TickerQDemo.Jobs
{
    public class ApiHealthCheckJob : InitTickerQStore
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiHealthCheckJob> _logger;

        public ApiHealthCheckJob(HttpClient httpClient, ILogger<ApiHealthCheckJob> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync("https://api.example.com/health", cancellationToken);
            var status = response.IsSuccessStatusCode ? "Healthy" : "Unhealthy";

            _logger.LogInformation("API Health Check: {Status} at {Time}", status, DateTime.Now);
        }

    }
}
