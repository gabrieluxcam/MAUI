namespace HelloMaui;

public partial class MainPage : ContentPage
{
	int _tapCount;
	readonly List<string> _features = new()
	{
		"iOS + Android ready",
		"Alerts for quick UX",
		"Device snapshot block",
		"Tap interaction sample",
		"Easy SDK hook points"
	};

	public MainPage()
	{
		try
		{
			InitializeComponent();
			BindableLayout.SetItemsSource(FeatureLayout, _features);
			UpdateSnapshot();
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[MainPage ctor error] {ex}");
			System.Diagnostics.Debug.WriteLine(ex);
			// Surface constructor errors instead of crashing the app
			Content = new ScrollView
			{
				Content = new Label
				{
					Text = ex.ToString(),
					FontSize = 14,
					TextColor = Colors.Red,
					Padding = 16
				}
			};
		}
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			UpdateSnapshot();
		}
		catch (Exception ex)
		{
			SemanticScreenReader.Announce("Error updating snapshot");
			Console.WriteLine($"[Snapshot error] {ex}");
			System.Diagnostics.Debug.WriteLine(ex);
		}
	}

	void UpdateSnapshot()
	{
		PlatformLabel.Text = DeviceInfo.Platform.ToString();
		VersionLabel.Text = DeviceInfo.VersionString;
		IdiomLabel.Text = DeviceInfo.Idiom.ToString();
		LastUpdatedLabel.Text = DateTime.Now.ToString("t");
	}

	async void OnShowWelcome(object sender, EventArgs e)
	{
		await DisplayAlert("Welcome", "This screen is ready for your SDK drop-in and demos simple interactions.", "Close");
	}

	void OnRefresh(object sender, EventArgs e)
	{
		UpdateSnapshot();
	}

	void OnCounterClicked(object sender, EventArgs e)
	{
		_tapCount++;
		CounterBtn.Text = $"Tap counter ({_tapCount})";
		SemanticScreenReader.Announce(CounterBtn.Text);
	}

	async void OnOpenActions(object sender, EventArgs e) => await Shell.Current.GoToAsync("ActionsPage");
	async void OnOpenLogin(object sender, EventArgs e) => await Shell.Current.GoToAsync("LoginPage");
	async void OnOpenPayment(object sender, EventArgs e) => await Shell.Current.GoToAsync("PaymentPage");
}

