using Models;
using ViewModels;

namespace Views
{
    public partial class TeachersPage : ContentPage
    {
        public TeachersPage() : this(new TeachersViewModel())
        {
        }

        public TeachersPage(TeachersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        // בקרת גישה: המסך פתוח רק למשתמש מחובר, ואורח מועבר לדף הפתיחה
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!AppSession.IsLoggedIn)
                await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
