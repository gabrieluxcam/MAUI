using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelloMaui.Services;

namespace HelloMaui.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _rememberMe;

    [ObservableProperty]
    private bool _isLoginSuccessful;

    [ObservableProperty]
    private string _lastAttemptStatus = "Idle";

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        Title = "Mock Login";
    }

    [RelayCommand]
    private async Task LoginSuccessAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            LastAttemptStatus = "Logging in...";

            var username = string.IsNullOrWhiteSpace(Email) ? "demo_user" : Email;
            var (success, message) = await _authService.LoginAsync(
                username,
                string.IsNullOrWhiteSpace(Password) ? "password" : Password,
                RememberMe
            );

            IsLoginSuccessful = success;
            LastAttemptStatus = message;
            StatusMessage = message;

            if (success)
            {
                // Track successful login with UXCam
                UxCamService.IdentifyUser(username, new Dictionary<string, object?>
                {
                    { "remember_me", RememberMe },
                    { "login_method", "success_button" }
                });
                UxCamService.LogEvent("Login_Success", new Dictionary<string, object?>
                {
                    { "username", username },
                    { "remember_me", RememberMe }
                });

                await Shell.Current.DisplayAlert("Success", message, "OK");
            }
        }
        catch (Exception ex)
        {
            LastAttemptStatus = $"Error: {ex.Message}";
            StatusMessage = ex.Message;

            UxCamService.LogEvent("Login_Error", new Dictionary<string, object?>
            {
                { "error", ex.Message }
            });
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LoginFailureAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            LastAttemptStatus = "Attempting login...";

            await Task.Delay(1500);

            IsLoginSuccessful = false;
            LastAttemptStatus = "Login failed: Invalid credentials";
            StatusMessage = "Login failed: Invalid credentials";

            // Track failed login with UXCam
            UxCamService.LogEvent("Login_Failed", new Dictionary<string, object?>
            {
                { "username", string.IsNullOrWhiteSpace(Email) ? "empty" : Email },
                { "reason", "invalid_credentials" }
            });

            await Shell.Current.DisplayAlert("Login Failed", "Invalid credentials provided", "OK");
        }
        catch (Exception ex)
        {
            LastAttemptStatus = $"Error: {ex.Message}";
            StatusMessage = ex.Message;

            UxCamService.LogEvent("Login_Error", new Dictionary<string, object?>
            {
                { "error", ex.Message }
            });
        }
        finally
        {
            IsBusy = false;
        }
    }
}
