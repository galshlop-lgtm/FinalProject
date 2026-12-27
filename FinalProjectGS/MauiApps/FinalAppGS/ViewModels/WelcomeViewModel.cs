using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        private string _description = string.Empty;

        // הסבר קצר על האפליקציה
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

        public ICommand NavigateToLoginCommand { get; }

        public ICommand NavigateToRegisterCommand { get; }

        public WelcomeViewModel()
        {
            Title = "ברוכים הבאים לשפיץ";
            Description = "ניהול המורים הפרטיים והשיעורים שלך במקום אחד.";

            NavigateToLoginCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("LoginPage");
            });

            NavigateToRegisterCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("RegisterPage");
            });
        }
    }
}
