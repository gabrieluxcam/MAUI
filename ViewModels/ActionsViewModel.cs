using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelloMaui.Services;

namespace HelloMaui.ViewModels;

public partial class ActionsViewModel : BaseViewModel
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string _lastAction = "Waiting...";

    [ObservableProperty]
    private int _eventCount;

    public ActionsViewModel(IApiService apiService)
    {
        _apiService = apiService;
        Title = "Actions Playground";
    }

    [RelayCommand]
    private async Task LogEventAsync()
    {
        await ExecuteActionAsync("Simple event logged", async () =>
        {
            await _apiService.SimulateApiCallAsync("event", 500);
            EventCount++;

            UxCamService.LogEvent("Action_SimpleEvent", new Dictionary<string, object?>
            {
                { "event_count", EventCount }
            });
        });
    }

    [RelayCommand]
    private async Task TriggerSuccessAsync()
    {
        await ExecuteActionAsync("Success flow triggered", async () =>
        {
            var result = await _apiService.SimulateApiCallAsync("success");

            UxCamService.LogEvent("Action_SuccessFlow", new Dictionary<string, object?>
            {
                { "result", result }
            });

            await Shell.Current.DisplayAlert("Success", result, "OK");
        });
    }

    [RelayCommand]
    private async Task TriggerWarningAsync()
    {
        await ExecuteActionAsync("Warning flow triggered", async () =>
        {
            var result = await _apiService.SimulateApiCallAsync("warning");

            UxCamService.LogEvent("Action_WarningFlow", new Dictionary<string, object?>
            {
                { "result", result }
            });

            await Shell.Current.DisplayAlert("Warning", result, "OK");
        });
    }

    [RelayCommand]
    private async Task TriggerErrorAsync()
    {
        await ExecuteActionAsync("Error flow triggered", async () =>
        {
            try
            {
                await _apiService.SimulateApiCallAsync("error");
            }
            catch (Exception ex)
            {
                UxCamService.LogEvent("Action_ErrorFlow", new Dictionary<string, object?>
                {
                    { "error", ex.Message }
                });

                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        });
    }

    [RelayCommand]
    private async Task TriggerTimedAsync()
    {
        await ExecuteActionAsync("Timed operation (3s)", async () =>
        {
            UxCamService.LogEvent("Action_TimedStart", new Dictionary<string, object?>
            {
                { "duration_ms", 3000 }
            });

            await _apiService.SimulateApiCallAsync("timed", 3000);

            UxCamService.LogEvent("Action_TimedComplete", new Dictionary<string, object?>
            {
                { "duration_ms", 3000 }
            });
        });
    }

    [RelayCommand]
    private async Task TriggerSyncAsync()
    {
        await ExecuteActionAsync("Background sync simulation", async () =>
        {
            UxCamService.LogEvent("Action_SyncStart", null);

            await _apiService.SimulateApiCallAsync("sync", 2000);

            UxCamService.LogEvent("Action_SyncComplete", null);
        });
    }

    [RelayCommand]
    private async Task OpenLoginAsync()
    {
        LastAction = "Navigating to Login...";
        UxCamService.LogEvent("Navigation", new Dictionary<string, object?> { { "from", "Actions" }, { "to", "Login" } });
        await Shell.Current.GoToAsync("//LoginPage");
    }

    [RelayCommand]
    private async Task OpenPaymentAsync()
    {
        LastAction = "Navigating to Payment...";
        UxCamService.LogEvent("Navigation", new Dictionary<string, object?> { { "from", "Actions" }, { "to", "Payment" } });
        await Shell.Current.GoToAsync("//PaymentPage");
    }

    [RelayCommand]
    private async Task TestNullReferenceAsync()
    {
        await ExecuteActionAsync("Testing NullReferenceException", async () =>
        {
            try
            {
                string? nullString = null;
                _ = nullString!.Length; // Force NullReferenceException
            }
            catch (Exception ex)
            {
                await ReportAndNotifyException(ex, "NullReference", "Simulated null object access");
            }
        });
    }

    [RelayCommand]
    private async Task TestInvalidOperationAsync()
    {
        await ExecuteActionAsync("Testing InvalidOperationException", async () =>
        {
            try
            {
                var emptyList = new List<int>();
                _ = emptyList.First(); // Throws InvalidOperationException
            }
            catch (Exception ex)
            {
                await ReportAndNotifyException(ex, "InvalidOperation", "Simulated empty sequence access");
            }
        });
    }

    [RelayCommand]
    private async Task TestArgumentExceptionAsync()
    {
        await ExecuteActionAsync("Testing ArgumentException", async () =>
        {
            try
            {
                ValidateUserInput(""); // Will throw ArgumentException
            }
            catch (Exception ex)
            {
                await ReportAndNotifyException(ex, "ArgumentValidation", "Simulated invalid user input");
            }
        });
    }

    [RelayCommand]
    private async Task TestNetworkExceptionAsync()
    {
        await ExecuteActionAsync("Testing Network Exception", async () =>
        {
            try
            {
                throw new HttpRequestException("Connection refused: Unable to reach api.example.com");
            }
            catch (Exception ex)
            {
                await ReportAndNotifyException(ex, "NetworkError", "Simulated API connection failure");
            }
        });
    }

    [RelayCommand]
    private async Task TestCustomExceptionAsync()
    {
        await ExecuteActionAsync("Testing Custom Business Exception", async () =>
        {
            try
            {
                throw new PaymentProcessingException("Card declined", "CARD_DECLINED", 402);
            }
            catch (Exception ex)
            {
                await ReportAndNotifyException(ex, "PaymentError", "Simulated payment processing failure");
            }
        });
    }

    private static void ValidateUserInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input cannot be empty", nameof(input));
    }

    private async Task ReportAndNotifyException(Exception ex, string category, string context)
    {
        var properties = new Dictionary<string, object?>
        {
            { "category", category },
            { "context", context },
            { "screen", "Actions" },
            { "timestamp", DateTime.UtcNow.ToString("o") },
            { "exception_type", ex.GetType().Name }
        };

        // Report the handled exception to UXCam
        UxCamService.ReportException(ex, properties);

        // Also log as an event for easier filtering in dashboard
        UxCamService.LogEvent($"HandledException_{category}", properties);

        // Show confirmation to user
        await Shell.Current.DisplayAlert(
            "Exception Reported",
            $"Type: {ex.GetType().Name}\nMessage: {ex.Message}\n\nSent to UXCam with category: {category}",
            "OK");
    }

    private async Task ExecuteActionAsync(string actionName, Func<Task> action)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            LastAction = $"{actionName}...";

            await action();

            LastAction = $"{actionName} - Completed at {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            LastAction = $"{actionName} - Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
