using Microsoft.EntityFrameworkCore;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQDemo.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

ConfigurationManager configuration = builder.Configuration;


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTickerQ(options =>
{
    options.SetMaxConcurrency(4);

    options.AddOperationalStore<AppDbContext>(ef =>
    {
        ef.UseModelCustomizerForMigrations(); // Required for migrations
        ef.CancelMissedTickersOnApplicationRestart();
    });

    options.AddDashboard(basePath: "/tickerq-dashboard");

    //options.AddDashboardBasicAuth(authOptions =>
    //{
    //    authOptions.Username = "admin";
    //    authOptions.Password = "admin";
    //});
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseTickerQ(); 
app.MapControllers();

app.Run();
