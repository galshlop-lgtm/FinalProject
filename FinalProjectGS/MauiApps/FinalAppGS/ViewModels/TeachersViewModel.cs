using System.Windows.Input;

namespace ViewModels
{
    public class TeachersViewModel : BaseViewModel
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

        public ICommand NavigateToTeacherDetailsCommand { get; }

        public TeachersViewModel()
        {
            Title = "המורים שלי";
            Description = "הצגת רשימת המורים והמקצועות שהם מלמדים.";

            NavigateToTeacherDetailsCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("TeacherDetailsPage");
            });
        }
    }
}
