using HelloMaui.ViewModels;

namespace HelloMaui;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Services.UxCamService.TagScreen("Login");
	}
}
