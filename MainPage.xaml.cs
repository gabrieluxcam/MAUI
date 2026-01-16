using HelloMaui.ViewModels;

namespace HelloMaui;

public partial class MainPage : ContentPage
{
	readonly List<string> _features = new()
	{
		"iOS + Android ready",
		"MVVM with CommunityToolkit",
		"Dark/Light theme support",
		"Modern navigation",
		"UXCam integration"
	};

	public MainPage(MainViewModel viewModel)
	{
		try
		{
			InitializeComponent();
			BindingContext = viewModel;
			BindableLayout.SetItemsSource(FeatureLayout, _features);
			UpdateSnapshot();
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[MainPage ctor error] {ex}");
			System.Diagnostics.Debug.WriteLine(ex);
		}
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			UpdateSnapshot();
			Services.UxCamService.TagScreen("Home");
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

	void OnRefresh(object sender, EventArgs e)
	{
		UpdateSnapshot();
	}
}

