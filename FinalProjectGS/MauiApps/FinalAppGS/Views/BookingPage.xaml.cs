using Models;
using ViewModels;

namespace Views
{
    public partial class BookingPage : ContentPage
    {
        public BookingPage() : this(new BookingViewModel())
        {
        }

        public BookingPage(BookingViewModel viewModel)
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
