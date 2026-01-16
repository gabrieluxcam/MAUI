using Microsoft.Extensions.Logging;
using Com.UXCam;
using CommunityToolkit.Maui;
using HelloMaui.Services;
using HelloMaui.ViewModels;

namespace HelloMaui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Register Services
		builder.Services.AddSingleton<IAuthService, AuthService>();
		builder.Services.AddSingleton<IPaymentService, PaymentService>();
		builder.Services.AddSingleton<IApiService, ApiService>();
		builder.Services.AddSingleton<IThemeService, ThemeService>();

		// Register ViewModels
		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<PaymentViewModel>();
		builder.Services.AddTransient<ActionsViewModel>();

		// Register Pages
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<PaymentPage>();
		builder.Services.AddTransient<ActionsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// UXCam Configuration
		UXCam.OptIntoSchematicRecordings();

		var uxConfig = new UXCamConfiguration("YOUR_UXCAM_APP_KEY");
		uxConfig.EnableAutomaticScreenNameTagging = false;
		uxConfig.EnableCrashHandling = true;
		uxConfig.EnableIntegrationLogging = true;
		uxConfig.EnableMultiSessionRecord = true;

		UXCam.Start(uxConfig);
		UXCam.SetUserIdentity("MAUI-HelloMaui");
		UXCam.LogEvent("App Started");

		return builder.Build();
	}
}
