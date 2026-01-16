using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelloMaui.Services;

namespace HelloMaui.ViewModels;

public partial class PaymentViewModel : BaseViewModel
{
    private readonly IPaymentService _paymentService;

    [ObservableProperty]
    private string _cardName = string.Empty;

    [ObservableProperty]
    private string _cardNumber = string.Empty;

    [ObservableProperty]
    private string _expiry = string.Empty;

    [ObservableProperty]
    private string _cvv = string.Empty;

    [ObservableProperty]
    private string _zip = string.Empty;

    [ObservableProperty]
    private string _previewText = "No card captured yet";

    [ObservableProperty]
    private bool _isCardValid;

    public PaymentViewModel(IPaymentService paymentService)
    {
        _paymentService = paymentService;
        Title = "Mock Payment";
    }

    partial void OnCardNumberChanged(string value)
    {
        IsCardValid = _paymentService.ValidateCardNumber(value);
        UpdatePreview();
    }

    partial void OnExpiryChanged(string value)
    {
        // Auto-format expiry as MM/YY
        if (value.Length == 2 && !value.Contains('/') && Expiry.Length < 3)
        {
            Expiry = value + "/";
        }

        UpdatePreview();
    }

    partial void OnCardNameChanged(string value) => UpdatePreview();

    private void UpdatePreview()
    {
        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            PreviewText = "No card captured yet";
            return;
        }

        var maskedNumber = _paymentService.MaskCardNumber(CardNumber);
        var name = string.IsNullOrWhiteSpace(CardName) ? "N/A" : CardName;
        var exp = string.IsNullOrWhiteSpace(Expiry) ? "MM/YY" : Expiry;

        PreviewText = $"{name}\n{maskedNumber}\nExp: {exp}";
    }

    [RelayCommand]
    private async Task AddCardAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            StatusMessage = "Processing card...";

            // Log payment attempt (with masked card info for security)
            var maskedCard = _paymentService.MaskCardNumber(CardNumber);
            UxCamService.LogEvent("Payment_Attempt", new Dictionary<string, object?>
            {
                { "card_masked", maskedCard },
                { "has_name", !string.IsNullOrWhiteSpace(CardName) },
                { "has_expiry", !string.IsNullOrWhiteSpace(Expiry) },
                { "has_zip", !string.IsNullOrWhiteSpace(Zip) }
            });

            var cardInfo = new CardInfo(CardName, CardNumber, Expiry, Cvv, Zip);
            var (success, message) = await _paymentService.ProcessPaymentAsync(cardInfo, 99.99m);

            StatusMessage = message;

            if (success)
            {
                UxCamService.LogEvent("Payment_Success", new Dictionary<string, object?>
                {
                    { "card_masked", maskedCard },
                    { "amount", 99.99 }
                });

                await Shell.Current.DisplayAlert("Success", message, "OK");
                ClearForm();
            }
            else
            {
                UxCamService.LogEvent("Payment_Failed", new Dictionary<string, object?>
                {
                    { "reason", message }
                });

                await Shell.Current.DisplayAlert("Error", message, "OK");
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";

            UxCamService.LogEvent("Payment_Error", new Dictionary<string, object?>
            {
                { "error", ex.Message }
            });

            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ClearForm()
    {
        CardName = string.Empty;
        CardNumber = string.Empty;
        Expiry = string.Empty;
        Cvv = string.Empty;
        Zip = string.Empty;
        PreviewText = "No card captured yet";
    }
}
