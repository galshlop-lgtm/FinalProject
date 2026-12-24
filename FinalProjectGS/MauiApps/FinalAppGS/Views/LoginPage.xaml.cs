using ViewModels;

namespace Views
{
    public partial class LoginPage : ContentPage
    {
        // ה-ViewModel מתקבל דרך Dependency Injection
        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
