namespace HelloMaui.Services;

public interface IApiService
{
    Task<string> SimulateApiCallAsync(string endpoint, int delayMs = 1000);
    Task<T> FetchDataAsync<T>(string endpoint) where T : class;
}
