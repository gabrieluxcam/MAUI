namespace HelloMaui.Services;

public class ApiService : IApiService
{
    public async Task<string> SimulateApiCallAsync(string endpoint, int delayMs = 1000)
    {
        await Task.Delay(delayMs);

        // Simulate different responses based on endpoint
        return endpoint switch
        {
            "success" => "Operation completed successfully",
            "warning" => "Operation completed with warnings",
            "error" => throw new Exception("Simulated API error"),
            "timeout" => throw new TimeoutException("Request timed out"),
            _ => $"API call to '{endpoint}' completed at {DateTime.Now:HH:mm:ss}"
        };
    }

    public async Task<T> FetchDataAsync<T>(string endpoint) where T : class
    {
        await Task.Delay(1500);

        // In a real app, this would make HTTP requests
        // For now, return mock data
        throw new NotImplementedException("Connect your real API here!");
    }
}
