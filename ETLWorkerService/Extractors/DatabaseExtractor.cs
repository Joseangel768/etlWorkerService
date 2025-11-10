using ETLWorkerService.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ETLWorkerService.Extractors
{
    public class DatabaseExtractor : IExtractor
    {
        private readonly string _connectionString;

        public DatabaseExtractor(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<dynamic>> ExtractAsync()
        {
            var results = new List<dynamic>();
            // Usa una tabla que realmente exista
            var query = "SELECT TOP 10 * FROM Clients";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(query, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            var fieldCount = reader.FieldCount;

            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < fieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                results.Add(row);
            }

            return results;
        }
    }
}
