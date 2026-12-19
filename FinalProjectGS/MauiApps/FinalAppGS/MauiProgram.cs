using FinalAppGS.Services;
using FinalAppGS.ViewModels;
using FinalAppGS.Views;
using Microsoft.Extensions.Logging;

namespace FinalAppGS;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // רישום שירות בסיס הנתונים כ-Singleton (מופע יחיד לכל חיי האפליקציה)
        builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

        // רישום מסכי ההתחברות וההרשמה וה-ViewModels שלהם
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<RegisterPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
