using FinalAppGS.Views;

namespace FinalAppGS;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("register", typeof(RegisterPage));
	}
}
