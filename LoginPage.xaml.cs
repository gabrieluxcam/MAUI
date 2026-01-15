namespace HelloMaui;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

	async void OnLoginSuccess(object sender, EventArgs e)
	{
		var email = EmailEntry.Text ?? "(empty)";
		var remember = RememberCheck.IsChecked ? "remembered" : "not remembered";
		StatusLabel.Text = $"Success for {email} ({remember})";
		await DisplayAlert("Login simulated", StatusLabel.Text, "Close");
	}

	async void OnLoginFailure(object sender, EventArgs e)
	{
		var email = EmailEntry.Text ?? "(empty)";
		StatusLabel.Text = $"Failure for {email}";
		await DisplayAlert("Login failed (simulated)", StatusLabel.Text, "Close");
	}
}
