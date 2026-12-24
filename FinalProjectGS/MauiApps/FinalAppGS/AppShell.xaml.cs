using Views;

namespace FinalAppGS;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		// דף פנימי שלא מופיע בתפריט
		Routing.RegisterRoute("TeacherDetailsPage", typeof(TeacherDetailsPage));
	}
}
