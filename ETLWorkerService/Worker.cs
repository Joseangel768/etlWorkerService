using ETLWorkerService.Interfaces;
using ETLWorkerService.Loaders;
using Microsoft.Extensions.Logging;

namespace ETLWorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IEnumerable<IExtractor> _extractors;
        private readonly DataLoader _dataLoader;

        public Worker(ILogger<Worker> logger, IEnumerable<IExtractor> extractors, DataLoader dataLoader)
        {
            _logger = logger;
            _extractors = extractors;
            _dataLoader = dataLoader;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Inicio del proceso ETL...");

            foreach (var extractor in _extractors)
            {
                var data = await extractor.ExtractAsync();
                var sourceName = extractor.GetType().Name.Replace("Extractor", "");
                _logger.LogInformation($"Se extrajeron {data.Count()} registros de {extractor.GetType().Name}");

                await _dataLoader.LoadAsync(data, sourceName);
            }

            _logger.LogInformation("Proceso ETL completado.");
        }
    }
}
