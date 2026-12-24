using Views;

namespace FinalAppGS;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		// דפים פנימיים שלא מופיעים בתפריט
		Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
		Routing.RegisterRoute("TeacherDetailsPage", typeof(TeacherDetailsPage));
	}
}
