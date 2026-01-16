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
