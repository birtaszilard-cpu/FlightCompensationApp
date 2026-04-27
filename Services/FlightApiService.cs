using System.Text.Json;

namespace FlightCompensationApp.Services
{
    public class FlightApiService
    {
        private readonly HttpClient _httpClient;

        public FlightApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> FlightExists(string flightNumber)
        {
            var url = "https://opensky-network.org/api/states/all";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("states", out var states))
                return false;

            foreach (var state in states.EnumerateArray())
            {
                if (state.GetArrayLength() > 1)
                {
                    var callsign = state[1].GetString()?.Trim();

                    if (!string.IsNullOrEmpty(callsign) &&
                        callsign.Contains(flightNumber.ToUpper()))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}