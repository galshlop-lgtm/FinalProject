using Microsoft.Extensions.Logging;
using Services;
using ViewModels;
using Views;

namespace FinalAppGS;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// רישום השירות כ-Singleton (מופע יחיד לכל חיי האפליקציה)
		builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

		// רישום המסכים שמשתמשים בשירות וה-ViewModels שלהם
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<RegisterViewModel>();
		builder.Services.AddTransient<RegisterPage>();
		builder.Services.AddTransient<ProfileViewModel>();
		builder.Services.AddTransient<ProfilePage>();
		builder.Services.AddTransient<AdminUsersViewModel>();
		builder.Services.AddTransient<AdminUsersPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
