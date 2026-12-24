using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    ((Command)RegisterCommand).ChangeCanExecute();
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
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                if (_confirmPassword != value)
                {
                    _confirmPassword = value;
                    OnPropertyChanged();
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand RegisterCommand { get; }

        // השירות מוזרק דרך הבנאי (Constructor Injection)
        public RegisterViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "הרשמה";

            RegisterCommand = new Command(async () => await OnRegisterAsync(), CanRegister);
        }

        // הכפתור פעיל רק כשכל שדות החובה מלאים והסיסמאות תואמות
        private bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   Password == ConfirmPassword;
        }

        private async Task OnRegisterAsync()
        {
            if (IsLoading) return;

            IsLoading = true;

            // בדיקה שהמשתמש אינו קיים כבר במערכת
            bool exists = await _databaseService.DoesUserExistAsync(Username.Trim());
            if (exists)
            {
                IsLoading = false;
                await ShowAlertAsync("שגיאה", "שם המשתמש כבר קיים במערכת", "אישור");
                return;
            }

            var newUser = new User
            {
                Username = Username.Trim(),
                Email = Email.Trim(),
                Password = Password
            };

            bool isSuccess = await _databaseService.RegisterUserAsync(newUser);
            IsLoading = false;

            if (isSuccess)
            {
                await ShowAlertAsync("הצלחה", "החשבון נוצר בהצלחה! כעת ניתן להתחבר", "אישור");
                // חזרה למסך ההתחברות
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await ShowAlertAsync("שגיאה", "ההרשמה נכשלה. ייתכן שהאימייל כבר רשום במערכת", "אישור");
            }
        }
    }
}
