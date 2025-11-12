using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkerServiceAWS;
using WorkerServiceAWS.Data;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Register Database Context
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(context.Configuration.GetConnectionString("AmzConnection")));

        //Register AmazonSPAPIClient so it can be injected
        services.AddScoped<AmazonSPAPIClient>();
        services.AddScoped<ApiSchedulerService>();
        services.AddScoped<ChannelServiceFactory>();
        services.AddScoped<EtsyService>();

        //Register Background Worker Service
        services.AddHostedService<AmazonSPAPIWorker>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders(); // Remove default logging providers
        logging.AddConsole(); // Use console logging instead of EventLog
    })
    .Build();

await host.RunAsync();
