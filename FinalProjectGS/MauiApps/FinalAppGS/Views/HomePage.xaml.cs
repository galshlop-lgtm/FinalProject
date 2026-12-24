using ViewModels;

namespace Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage() : this(new HomeViewModel())
        {
        }

        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
