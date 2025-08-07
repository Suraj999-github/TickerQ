using Microsoft.AspNetCore.Mvc;
using TickerQ.Utilities;
using TickerQ.Utilities.Interfaces.Managers;
using TickerQ.Utilities.Models.Ticker;

namespace TickerQDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JobController : ControllerBase
    {
        private readonly ITimeTickerManager<TimeTicker> _timeTickerManager;

        private readonly ICronTickerManager<CronTicker> _cronTickerManager;
        public JobController(ITimeTickerManager<TimeTicker> timeTickerManager, ICronTickerManager<CronTicker> cronTickerManager)
        {
            _timeTickerManager = timeTickerManager;
            _cronTickerManager = cronTickerManager;


        }

        // Fire-and-Forget: executes immediately once
        [HttpPost("fire-and-forget")]
        public async Task<IActionResult> FireAndForgetJobAsync()
        {
            await _timeTickerManager.AddAsync(new TimeTicker
            {
                Function = "SendWelcome",
                ExecutionTime = DateTime.UtcNow,
                Request = TickerHelper.CreateTickerRequest<string>("User123"),
                Retries = 3,
                RetryIntervals = new[] { 30, 60, 120 }, // Retry after 30s, 60s, then 2min

            });

            return Ok("Fire-and-Forget Job Enqueued");
        }

        // Delayed Job: executes once after delay
        [HttpPost("delayed")]
        public async Task<IActionResult> DelayedJobAsync()
        {
            await _timeTickerManager.AddAsync(new TimeTicker
            {
                Function = "SendWelcome",
                ExecutionTime = DateTime.UtcNow.AddSeconds(30),
                Request = TickerHelper.CreateTickerRequest<string>("User123"),
                Retries = 3,
                RetryIntervals = new[] { 30, 60, 120 }, // Retry after 30s, 60s, then 2min


            });

            return Ok("Delayed Job Scheduled (30 seconds)");
        }

        // Recurring Job: executes on a schedule (e.g., every minute)
        [HttpPost("recurring")]
        public async Task<IActionResult> RecurringJobAsync()
        {

            await _cronTickerManager.AddAsync(new CronTicker
            {
                Function = "CleanupLogs",
                Expression = "0 */6 * * *",
                Retries = 2,
                RetryIntervals = new[] { 60, 300 }
            });

            return Ok("Recurring Job Scheduled (every minute)");
        }


    }
}
