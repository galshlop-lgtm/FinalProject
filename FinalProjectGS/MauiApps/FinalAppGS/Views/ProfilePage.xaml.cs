using Models;
using ViewModels;

namespace Views
{
    public partial class ProfilePage : ContentPage
    {
        // ה-ViewModel מתקבל דרך Dependency Injection
        public ProfilePage(ProfileViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        // בקרת גישה: המסך פתוח רק למשתמש מחובר, ואורח מועבר לדף הפתיחה
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!AppSession.IsLoggedIn)
            {
                await Shell.Current.GoToAsync("//WelcomePage");
                return;
            }

            if (BindingContext is ProfileViewModel viewModel)
                viewModel.LoadProfile();
        }
    }
}
