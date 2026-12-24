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
    }
}
