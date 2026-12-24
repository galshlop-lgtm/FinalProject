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
    }
}
