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

        // בדיקת הפרטים מול השירות והחזרת תוצאה מפורטת
        private async Task<AuthResult> AuthenticateAsync()
        {
            var user = await _databaseService.ValidateUserAsync(Username.Trim(), Password);

            if (user == null)
                return new AuthResult { IsSuccess = false, ErrorMessage = "שם משתמש או סיסמה שגויים" };

            if (user.IsBlocked)
                return new AuthResult { IsSuccess = false, ErrorMessage = "החשבון נחסם על ידי מנהל" };

            return new AuthResult { IsSuccess = true, AuthenticatedUser = user };
        }

        private async Task OnLoginAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            var result = await AuthenticateAsync();
            IsLoading = false;

            if (result.IsSuccess)
            {
                // שמירת המשתמש המחובר ומעבר למסך הראשי
                AppSession.CurrentUser = result.AuthenticatedUser;
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await ShowAlertAsync("שגיאה", result.ErrorMessage, "אישור");
            }
        }
    }
}
