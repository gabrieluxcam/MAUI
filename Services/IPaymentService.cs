namespace HelloMaui.Services;

public record CardInfo(string CardholderName, string CardNumber, string Expiry, string Cvv, string Zip);

public interface IPaymentService
{
    Task<(bool Success, string Message)> ProcessPaymentAsync(CardInfo cardInfo, decimal amount);
    string MaskCardNumber(string cardNumber);
    bool ValidateCardNumber(string cardNumber);
    bool ValidateExpiry(string expiry);
}
