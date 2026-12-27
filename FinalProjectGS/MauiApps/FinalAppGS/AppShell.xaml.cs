using ViewModels;
using Views;

namespace FinalAppGS;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		BindingContext = new AppShellViewModel();

		// דפים פנימיים שלא מופיעים בתפריט
		Routing.RegisterRoute("LoginPage", typeof(LoginPage));
		Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
		Routing.RegisterRoute("TeacherDetailsPage", typeof(TeacherDetailsPage));
	}
}
