using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelloMaui.Services;

namespace HelloMaui.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly IThemeService _themeService;
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _welcomeMessage = "Welcome to HelloMaui!";

    [ObservableProperty]
    private int _clickCount;

    [ObservableProperty]
    private string _currentTheme = "System";

    [ObservableProperty]
    private bool _isDarkMode;

    public MainViewModel(IThemeService themeService, IAuthService authService)
    {
        _themeService = themeService;
        _authService = authService;
        Title = "HelloMaui";

        UpdateThemeDisplay();
        _themeService.ThemeChanged += (s, e) => UpdateThemeDisplay();

        if (_authService.IsAuthenticated)
        {
            WelcomeMessage = $"Welcome back, {_authService.CurrentUser}!";
        }
    }

    [RelayCommand]
    private void IncrementCounter()
    {
        ClickCount++;
        StatusMessage = ClickCount == 1
            ? "Clicked 1 time"
            : $"Clicked {ClickCount} times";

        UxCamService.LogEvent("Counter_Tapped", new Dictionary<string, object?>
        {
            { "count", ClickCount }
        });
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        var newTheme = _themeService.CurrentTheme switch
        {
            AppThemeOption.Light => AppThemeOption.Dark,
            AppThemeOption.Dark => AppThemeOption.System,
            _ => AppThemeOption.Light
        };

        _themeService.SetTheme(newTheme);

        UxCamService.LogEvent("Theme_Changed", new Dictionary<string, object?>
        {
            { "new_theme", newTheme.ToString() }
        });
    }

    [RelayCommand]
    private async Task NavigateToLoginAsync()
    {
        UxCamService.LogEvent("Navigation", new Dictionary<string, object?> { { "destination", "Login" } });
        await Shell.Current.GoToAsync("//LoginPage");
    }

    [RelayCommand]
    private async Task NavigateToPaymentAsync()
    {
        UxCamService.LogEvent("Navigation", new Dictionary<string, object?> { { "destination", "Payment" } });
        await Shell.Current.GoToAsync("//PaymentPage");
    }

    [RelayCommand]
    private async Task NavigateToActionsAsync()
    {
        UxCamService.LogEvent("Navigation", new Dictionary<string, object?> { { "destination", "Actions" } });
        await Shell.Current.GoToAsync("//ActionsPage");
    }

    private void UpdateThemeDisplay()
    {
        CurrentTheme = _themeService.CurrentTheme.ToString();
        IsDarkMode = _themeService.CurrentTheme == AppThemeOption.Dark ||
            (_themeService.CurrentTheme == AppThemeOption.System &&
             Application.Current?.RequestedTheme == Microsoft.Maui.ApplicationModel.AppTheme.Dark);
    }
}
