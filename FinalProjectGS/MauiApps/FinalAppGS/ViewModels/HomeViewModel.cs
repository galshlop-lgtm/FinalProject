using System.Windows.Input;

namespace ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private string _description = string.Empty;

        // הסבר על ייעוד המסך
        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand NavigateToTeachersCommand { get; }

        public ICommand NavigateToBookingCommand { get; }

        public ICommand NavigateToLessonsCommand { get; }

        public HomeViewModel()
        {
            Title = "דף הבית";
            Description = "הצגת פרטי השיעור הבא.";

            NavigateToTeachersCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//TeachersPage");
            });

            NavigateToBookingCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//BookingPage");
            });

            NavigateToLessonsCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//LessonsPage");
            });
        }
    }
}
