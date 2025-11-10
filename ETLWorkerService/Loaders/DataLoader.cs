using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ETLWorkerService.Loaders
{
    public class DataLoader
    {
        private readonly string _connectionString;
        private readonly ILogger<DataLoader> _logger;

        public DataLoader(string connectionString, ILogger<DataLoader> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public async Task LoadAsync(IEnumerable<dynamic> data, string fuente)
        {
            if (data == null || !data.Any())
            {
                _logger.LogWarning($"No hay datos para insertar desde {fuente}");
                return;
            }

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            foreach (var item in data)
            {
                var json = JsonSerializer.Serialize(item);
                var cmd = new SqlCommand(
                    "INSERT INTO StagingData (Fuente, Contenido) VALUES (@Fuente, @Contenido)",
                    conn
                );

                cmd.Parameters.AddWithValue("@Fuente", fuente);
                cmd.Parameters.AddWithValue("@Contenido", json);

                await cmd.ExecuteNonQueryAsync();
            }

            _logger.LogInformation($"Se insertaron {data.Count()} registros en StagingData desde {fuente}");
        }
    }
}
