using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    // הפרופיל של המשתמש המחובר: צפייה בפרטים, עדכון שלהם ושינוי סיסמה
    public class ProfileViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _roleText = string.Empty;
        private string _currentPassword = string.Empty;
        private string _newPassword = string.Empty;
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
                    ((Command)UpdateDetailsCommand).ChangeCanExecute();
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
                    ((Command)UpdateDetailsCommand).ChangeCanExecute();
                }
            }
        }

        public string RoleText
        {
            get => _roleText;
            set
            {
                if (_roleText != value)
                {
                    _roleText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CurrentPassword
        {
            get => _currentPassword;
            set
            {
                if (_currentPassword != value)
                {
                    _currentPassword = value;
                    OnPropertyChanged();
                    ((Command)ChangePasswordCommand).ChangeCanExecute();
                }
            }
        }

        public string NewPassword
        {
            get => _newPassword;
            set
            {
                if (_newPassword != value)
                {
                    _newPassword = value;
                    OnPropertyChanged();
                    ((Command)ChangePasswordCommand).ChangeCanExecute();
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
                    ((Command)ChangePasswordCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand UpdateDetailsCommand { get; }

        public ICommand ChangePasswordCommand { get; }

        // השירות מוזרק דרך הבנאי (Constructor Injection)
        public ProfileViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "הפרופיל שלי";

            UpdateDetailsCommand = new Command(async () => await OnUpdateDetailsAsync(), CanUpdateDetails);
            ChangePasswordCommand = new Command(async () => await OnChangePasswordAsync(), CanChangePassword);
        }

        // טעינת הפרטים של המשתמש המחובר בכל כניסה למסך
        public void LoadProfile()
        {
            var user = AppSession.CurrentUser;
            if (user == null) return;

            Username = user.Username;
            Email = user.Email;
            RoleText = user.RoleText;
            ClearPasswords();
        }

        private void ClearPasswords()
        {
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }

        private bool CanUpdateDetails()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email);
        }

        // הכפתור פעיל רק כשכל השדות מלאים והסיסמה החדשה תואמת לאימות
        private bool CanChangePassword()
        {
            return !string.IsNullOrWhiteSpace(CurrentPassword) &&
                   !string.IsNullOrWhiteSpace(NewPassword) &&
                   NewPassword == ConfirmPassword;
        }

        private async Task OnUpdateDetailsAsync()
        {
            var user = AppSession.CurrentUser;
            if (IsLoading || user == null) return;

            IsLoading = true;
            bool isSuccess = await _databaseService.UpdateUserDetailsAsync(user.Id, Username.Trim(), Email.Trim());

            // שמירת הפרטים המעודכנים במשתמש המחובר
            if (isSuccess)
                AppSession.CurrentUser = await _databaseService.GetUserAsync(Username.Trim());

            IsLoading = false;

            if (isSuccess)
                await ShowAlertAsync("הצלחה", "הפרטים עודכנו", "אישור");
            else
                await ShowAlertAsync("שגיאה", "שם המשתמש או האימייל כבר קיימים במערכת", "אישור");
        }

        private async Task OnChangePasswordAsync()
        {
            var user = AppSession.CurrentUser;
            if (IsLoading || user == null) return;

            IsLoading = true;
            bool isSuccess = await _databaseService.ChangePasswordAsync(user.Id, CurrentPassword, NewPassword);
            IsLoading = false;

            if (isSuccess)
            {
                ClearPasswords();
                await ShowAlertAsync("הצלחה", "הסיסמה שונתה", "אישור");
            }
            else
            {
                await ShowAlertAsync("שגיאה", "הסיסמה הנוכחית שגויה", "אישור");
            }
        }
    }
}
