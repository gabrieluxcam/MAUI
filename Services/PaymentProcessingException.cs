namespace HelloMaui.Services;

/// <summary>
/// Custom exception for payment processing errors.
/// </summary>
public class PaymentProcessingException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }

    public PaymentProcessingException(string message, string errorCode, int statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public override string ToString() =>
        $"PaymentProcessingException: {Message} (Code: {ErrorCode}, Status: {StatusCode})";
}
