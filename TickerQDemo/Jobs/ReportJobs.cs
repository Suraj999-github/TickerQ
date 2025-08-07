using TickerQ.Utilities.Base;

namespace TickerQDemo.Jobs
{
    public class ReportJobs
    {
        [TickerFunction(functionName: "GenerateDailyReport", cronExpression: "0 6 * * *")]
        public async Task<bool> GenerateDailyReport()
        {
            Console.WriteLine("tickerContext.Request"); // Output: User123
            return await Task.FromResult(true);
        }
    }
}
