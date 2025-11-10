using ETLWorkerService.Interfaces;
using System.Net.Http.Json;

namespace ETLWorkerService.Extractors
{
    public class ApiExtractor : IExtractor
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ApiExtractor(HttpClient httpClient, string apiUrl)
        {
            _httpClient = httpClient;
            _apiUrl = apiUrl;
        }

        public async Task<IEnumerable<dynamic>> ExtractAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<IEnumerable<dynamic>>(_apiUrl);
            return data ?? new List<dynamic>();
        }
    }
}
