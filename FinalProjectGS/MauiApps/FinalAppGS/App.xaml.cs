namespace FinalAppGS;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// ב-Windows בעברית כפתורי התפריט והחזרה לא מגיבים כשמסגרת החלון מימין לשמאל. הדפים עצמם נשארים מימין לשמאל
		return new Window(new AppShell()) { FlowDirection = FlowDirection.LeftToRight };
	}
}
