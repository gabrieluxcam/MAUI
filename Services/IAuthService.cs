namespace HelloMaui.Services;

public interface IAuthService
{
    Task<(bool Success, string Message)> LoginAsync(string username, string password, bool rememberMe);
    Task<bool> LogoutAsync();
    bool IsAuthenticated { get; }
    string? CurrentUser { get; }
}
