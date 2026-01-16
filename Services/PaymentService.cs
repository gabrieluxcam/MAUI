using System.Text.RegularExpressions;

namespace HelloMaui.Services;

public class PaymentService : IPaymentService
{
    public async Task<(bool Success, string Message)> ProcessPaymentAsync(CardInfo cardInfo, decimal amount)
    {
        // Simulate network delay
        await Task.Delay(2000);

        // Mock validation
        if (string.IsNullOrWhiteSpace(cardInfo.CardholderName))
        {
            return (false, "Cardholder name is required");
        }

        if (!ValidateCardNumber(cardInfo.CardNumber))
        {
            return (false, "Invalid card number format");
        }

        if (!ValidateExpiry(cardInfo.Expiry))
        {
            return (false, "Invalid expiry date");
        }

        // Simulate success
        return (true, $"Payment of ${amount:F2} processed successfully!");
    }

    public string MaskCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return string.Empty;

        var digits = Regex.Replace(cardNumber, @"\D", "");

        if (digits.Length < 4)
            return new string('*', digits.Length);

        var lastFour = digits[^4..];
        var masked = new string('*', Math.Max(0, digits.Length - 4));

        return $"{masked}{lastFour}";
    }

    public bool ValidateCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return false;

        var digits = Regex.Replace(cardNumber, @"\D", "");

        // Basic length check (most cards are 13-19 digits)
        return digits.Length >= 13 && digits.Length <= 19;
    }

    public bool ValidateExpiry(string expiry)
    {
        if (string.IsNullOrWhiteSpace(expiry))
            return false;

        // Expected format: MM/YY
        var match = Regex.Match(expiry, @"^(\d{2})/(\d{2})$");

        if (!match.Success)
            return false;

        if (!int.TryParse(match.Groups[1].Value, out int month) ||
            !int.TryParse(match.Groups[2].Value, out int year))
            return false;

        if (month < 1 || month > 12)
            return false;

        // Check if card is expired
        var now = DateTime.Now;
        var expiryDate = new DateTime(2000 + year, month, 1).AddMonths(1).AddDays(-1);

        return expiryDate >= now;
    }
}
