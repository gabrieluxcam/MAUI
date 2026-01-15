namespace HelloMaui;

public partial class ActionsPage : ContentPage
{
	public ActionsPage()
	{
		InitializeComponent();
	}

	async void OnEventClicked(object sender, EventArgs e) => await ShowAction("Logged simple event");
	async void OnSuccessClicked(object sender, EventArgs e) => await ShowAction("Success flow simulated");
	async void OnWarningClicked(object sender, EventArgs e) => await ShowAction("Warning flow simulated");
	async void OnErrorClicked(object sender, EventArgs e) => await ShowAction("Error flow simulated");
	async void OnTimedClicked(object sender, EventArgs e) => await ShowAction("Timed operation started");
	async void OnSyncClicked(object sender, EventArgs e) => await ShowAction("Background sync triggered");

	async void OnOpenLogin(object sender, EventArgs e) => await Shell.Current.GoToAsync("LoginPage");
	async void OnOpenPayment(object sender, EventArgs e) => await Shell.Current.GoToAsync("PaymentPage");

	async Task ShowAction(string message)
	{
		LastActionLabel.Text = message;
		await DisplayAlert("Action", message, "Close");
	}
}
