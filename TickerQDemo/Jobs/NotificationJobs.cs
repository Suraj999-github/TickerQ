using TickerQ.Utilities.Base;
using TickerQ.Utilities.Models;

namespace TickerQDemo.Jobs
{
    public class NotificationJobs
    {
        [TickerFunction(functionName: "SendWelcome")]
        public Task SendWelcome(TickerFunctionContext<string> tickerContext, CancellationToken ct)
        {
            Console.WriteLine(tickerContext.Request); // Output: User123
            return Task.CompletedTask;
        }
    }
}
