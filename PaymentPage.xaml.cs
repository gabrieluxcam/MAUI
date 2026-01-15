namespace HelloMaui;

public partial class PaymentPage : ContentPage
{
	public PaymentPage()
	{
		InitializeComponent();
	}

	async void OnAddCard(object sender, EventArgs e)
	{
		var masked = MaskCard(CardNumberEntry.Text);
		var exp = ExpiryEntry.Text ?? "--/--";
		var name = string.IsNullOrWhiteSpace(CardNameEntry.Text) ? "Cardholder" : CardNameEntry.Text;

		PreviewLabel.Text = $"{name} • {masked} • Exp {exp}";

		await DisplayAlert("Card captured (simulated)", PreviewLabel.Text, "Close");
	}

	string MaskCard(string? card)
	{
		if (string.IsNullOrWhiteSpace(card))
			return "•••• •••• •••• ••••";

		var digits = new string(card.Where(char.IsDigit).ToArray());
		if (digits.Length < 4)
			return "•••• •••• •••• ••••";

		var last4 = digits[^4..];
		return $"•••• •••• •••• {last4}";
	}
}
