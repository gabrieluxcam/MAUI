using HelloMaui.ViewModels;

namespace HelloMaui;

public partial class ActionsPage : ContentPage
{
	public ActionsPage(ActionsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Services.UxCamService.TagScreen("Actions");
	}
}
