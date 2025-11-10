using ETLWorkerService;
using ETLWorkerService.Extractors;
using ETLWorkerService.Interfaces;
using ETLWorkerService.Loaders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Linq;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var config = context.Configuration;
        var csvPaths = config.GetSection("Sources:CsvPaths").Get<string[]>();
        string dbConn = config["Sources:Database"];
        string apiUrl = config["Sources:ApiUrl"];

        foreach (var path in csvPaths)
            services.AddSingleton<IExtractor>(new CsvExtractor(path));

        services.AddSingleton<IExtractor>(new DatabaseExtractor(dbConn));
        services.AddSingleton<IExtractor>(new ApiExtractor(new HttpClient(), apiUrl));

        services.AddSingleton<DataLoader>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var connectionString = config["Sources:Database"];
            var logger = sp.GetRequiredService<ILogger<DataLoader>>();
            return new DataLoader(connectionString, logger);
        });

        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();