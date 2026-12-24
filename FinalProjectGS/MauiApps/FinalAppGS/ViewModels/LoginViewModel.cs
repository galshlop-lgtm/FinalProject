using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand LoginCommand { get; }

        public ICommand NavigateToRegisterCommand { get; }

        // השירות מוזרק דרך הבנאי (Constructor Injection)
        public LoginViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "התחברות";

            LoginCommand = new Command(async () => await OnLoginAsync(), CanLogin);

            NavigateToRegisterCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("RegisterPage");
            });
        }

        // הכפתור פעיל רק כששני השדות מלאים
        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private async Task OnLoginAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            var user = await _databaseService.ValidateUserAsync(Username.Trim(), Password);
            IsLoading = false;

            if (user != null)
            {
                // שמירת המשתמש המחובר ומעבר למסך הראשי
                AppSession.CurrentUser = user;
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await ShowAlertAsync("שגיאה", "שם משתמש או סיסמה שגויים", "אישור");
            }
        }
    }
}
