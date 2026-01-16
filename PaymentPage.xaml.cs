using HelloMaui.ViewModels;

namespace HelloMaui;

public partial class PaymentPage : ContentPage
{
	public PaymentPage(PaymentViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Services.UxCamService.TagScreen("Payment");
		Services.UxCamService.BeginSensitiveMode();
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		Services.UxCamService.EndSensitiveMode();
	}
}
