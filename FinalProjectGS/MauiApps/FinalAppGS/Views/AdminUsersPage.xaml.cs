using Models;
using ViewModels;

namespace Views
{
    public partial class AdminUsersPage : ContentPage
    {
        // ה-ViewModel מתקבל דרך Dependency Injection
        public AdminUsersPage(AdminUsersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        // בקרת גישה: המסך פתוח רק למנהל. משתמש רשום מועבר לדף הבית ואורח לדף הפתיחה
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!AppSession.IsAdmin)
            {
                await Shell.Current.GoToAsync(AppSession.IsLoggedIn ? "//HomePage" : "//WelcomePage");
                return;
            }

            if (BindingContext is AdminUsersViewModel viewModel)
                await viewModel.LoadUsersAsync();
        }
    }
}
