using Models;
using ViewModels;

namespace Views
{
    public partial class TeacherDetailsPage : ContentPage
    {
        public TeacherDetailsPage() : this(new TeacherDetailsViewModel())
        {
        }

        public TeacherDetailsPage(TeacherDetailsViewModel viewModel)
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
