using System.Net.Http.Json;
using SmartHouse.Domain.Models.DBModels;

public class AIPredictionService
{
    private readonly HttpClient _http;

    public AIPredictionService(HttpClient http)
    {
        _http = http;
    }

    public async Task<int?> PredictRunOutDaysAsync(RunOutPredictionRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("http://localhost:8000/predict-days", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
                return result?["predicted_days"];
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ AI prediction failed: {ex.Message}");
            return null;
        }
    }
}
