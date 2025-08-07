using TickerQDemo.Context;
using TickerQDemo.Migrations;
namespace TickerQDemo.Jobs
{
    public class CleanupJob : InitTickerQStore
    {
        private readonly AppDbContext _dbContext;

        public CleanupJob(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var cutoff = DateTime.UtcNow.AddDays(-30);
            Console.WriteLine("==============" + cutoff);

        }
    }
}
