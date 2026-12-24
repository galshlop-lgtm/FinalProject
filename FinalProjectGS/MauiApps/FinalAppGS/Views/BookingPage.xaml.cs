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
    }
}
