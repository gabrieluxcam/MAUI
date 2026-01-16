namespace HelloMaui.Services;

public class ThemeService : IThemeService
{
    public event EventHandler<AppThemeOption>? ThemeChanged;

    public AppThemeOption CurrentTheme { get; private set; }

    public ThemeService()
    {
        // Load saved theme preference
        var savedTheme = Preferences.Default.Get("AppTheme", AppThemeOption.System.ToString());
        CurrentTheme = Enum.Parse<AppThemeOption>(savedTheme);
        ApplyTheme(CurrentTheme);
    }

    public void SetTheme(AppThemeOption theme)
    {
        if (CurrentTheme == theme)
            return;

        CurrentTheme = theme;
        Preferences.Default.Set("AppTheme", theme.ToString());
        ApplyTheme(theme);

        ThemeChanged?.Invoke(this, theme);
    }

    private void ApplyTheme(AppThemeOption theme)
    {
        if (Application.Current == null)
            return;

        Application.Current.UserAppTheme = theme switch
        {
            AppThemeOption.Light => Microsoft.Maui.ApplicationModel.AppTheme.Light,
            AppThemeOption.Dark => Microsoft.Maui.ApplicationModel.AppTheme.Dark,
            AppThemeOption.System => Microsoft.Maui.ApplicationModel.AppTheme.Unspecified,
            _ => Microsoft.Maui.ApplicationModel.AppTheme.Unspecified
        };
    }
}
