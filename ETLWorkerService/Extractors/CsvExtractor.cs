using CsvHelper;
using ETLWorkerService.Interfaces;
using System.Globalization;

namespace ETLWorkerService.Extractors
{
    public class CsvExtractor : IExtractor
    {
        private readonly string _filePath;

        public CsvExtractor(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<IEnumerable<dynamic>> ExtractAsync()
        {
            var list = new List<dynamic>();

            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            await foreach (var record in csv.GetRecordsAsync<dynamic>())
            {
                list.Add(record);
            }

            return list;
        }
    }
}
