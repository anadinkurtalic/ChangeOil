using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text.Json;

namespace ChangeOil.Services.Geo
{
    /// <summary>
    /// Driving distances from OSRM (routing over OpenStreetMap data, no API key), with one "table" request for all
    /// destinations. The server is set by OSRM_URL in the .env file.
    /// </summary>
    public class OsrmRoadDistanceClient : IRoadDistanceClient
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly ILogger<OsrmRoadDistanceClient> _logger;

        public OsrmRoadDistanceClient(HttpClient httpClient, IConfiguration configuration, ILogger<OsrmRoadDistanceClient> logger)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = Timeout;
            // The public OSRM server refuses requests that do not say which application sends them.
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("ChangeOil/1.0 (RS2 student project)");
            _baseUrl = (configuration["OSRM_URL"] ?? string.Empty).TrimEnd('/');
            _logger = logger;
        }

        public async Task<double?[]?> GetKilometresAsync(GeoPoint origin, IReadOnlyList<GeoPoint> destinations)
        {
            if (destinations.Count == 0)
            {
                return Array.Empty<double?>();
            }
            if (string.IsNullOrWhiteSpace(_baseUrl))
            {
                return null;
            }

            // OSRM expects "longitude,latitude"; the first point is the origin (sources=0).
            var points = string.Join(';', new[] { origin }.Concat(destinations)
                .Select(p => string.Create(CultureInfo.InvariantCulture, $"{p.Longitude:0.######},{p.Latitude:0.######}")));
            var url = $"{_baseUrl}/table/v1/driving/{points}?sources=0&annotations=distance";

            try
            {
                using var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
                var root = json.RootElement;
                if (root.GetProperty("code").GetString() != "Ok")
                {
                    _logger.LogWarning("OSRM returned code {Code}; straight-line distances are used.", root.GetProperty("code").GetString());
                    return null;
                }

                // distances[0] = metres from the origin to itself, then to every destination.
                var row = root.GetProperty("distances")[0];
                return destinations
                    .Select((_, i) => row[i + 1].ValueKind == JsonValueKind.Number ? row[i + 1].GetDouble() / 1000 : (double?)null)
                    .ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Road distances could not be loaded from OSRM; straight-line distances are used.");
                return null;
            }
        }
    }
}
