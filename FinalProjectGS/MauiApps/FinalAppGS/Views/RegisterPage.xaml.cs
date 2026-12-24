using ViewModels;

namespace Views
{
    public partial class RegisterPage : ContentPage
    {
        // ה-ViewModel מתקבל דרך Dependency Injection
        public RegisterPage(RegisterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
