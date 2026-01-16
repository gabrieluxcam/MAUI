namespace HelloMaui.Services;

public class AuthService : IAuthService
{
    private string? _currentUser;

    public bool IsAuthenticated => !string.IsNullOrEmpty(_currentUser);
    public string? CurrentUser => _currentUser;

    public AuthService()
    {
        // Check if user was previously logged in
        if (Preferences.Default.Get("RememberMe", false))
        {
            _currentUser = SecureStorage.Default.GetAsync("CurrentUser").Result;
        }
    }

    public async Task<(bool Success, string Message)> LoginAsync(string username, string password, bool rememberMe)
    {
        // Simulate network delay
        await Task.Delay(1500);

        // Mock validation - accept any non-empty credentials
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Username and password are required");
        }

        // Simulate occasional login failures for demonstration
        if (username.ToLower() == "error")
        {
            return (false, "Invalid credentials");
        }

        // Store authentication state
        _currentUser = username;

        if (rememberMe)
        {
            Preferences.Default.Set("RememberMe", true);
            await SecureStorage.Default.SetAsync("CurrentUser", username);
        }
        else
        {
            Preferences.Default.Remove("RememberMe");
            SecureStorage.Default.Remove("CurrentUser");
        }

        return (true, $"Welcome back, {username}!");
    }

    public async Task<bool> LogoutAsync()
    {
        await Task.Delay(500);

        _currentUser = null;
        Preferences.Default.Remove("RememberMe");
        SecureStorage.Default.Remove("CurrentUser");

        return true;
    }
}
