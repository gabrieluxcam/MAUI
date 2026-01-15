namespace HelloMaui;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("ActionsPage", typeof(ActionsPage));
		Routing.RegisterRoute("LoginPage", typeof(LoginPage));
		Routing.RegisterRoute("PaymentPage", typeof(PaymentPage));
	}
}
