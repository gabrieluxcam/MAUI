namespace HelloMaui.Services;

public enum AppThemeOption
{
    Light,
    Dark,
    System
}

public interface IThemeService
{
    AppThemeOption CurrentTheme { get; }
    void SetTheme(AppThemeOption theme);
    event EventHandler<AppThemeOption>? ThemeChanged;
}
