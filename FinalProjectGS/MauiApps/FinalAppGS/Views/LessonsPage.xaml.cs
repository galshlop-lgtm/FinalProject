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
    }
}
