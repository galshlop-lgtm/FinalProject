using Models;
using ViewModels;

namespace Views
{
    public partial class LessonsPage : ContentPage
    {
        public LessonsPage() : this(new LessonsViewModel())
        {
        }

        public LessonsPage(LessonsViewModel viewModel)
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
