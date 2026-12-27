using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    // שורה אחת ברשימת המשתמשים, עם הפעולות שהמנהל יכול לבצע עליה
    public class UserItemViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;
        private readonly User _user;
        private readonly Action<UserItemViewModel> _onDeleted;

        public string Username => _user.Username;

        public string Email => _user.Email;

        public string RoleText => _user.RoleText;

        public string StatusText => _user.IsBlocked ? "חסום" : "פעיל";

        public string RoleButtonText => _user.Role == "Admin" ? "הסר מנהל" : "הפוך למנהל";

        public string BlockButtonText => _user.IsBlocked ? "בטל חסימה" : "חסום";

        // המנהל לא יכול לשנות או למחוק את החשבון של עצמו
        public bool CanManage => AppSession.CurrentUser != null && AppSession.CurrentUser.Id != _user.Id;

        public ICommand ToggleRoleCommand { get; }

        public ICommand ToggleBlockCommand { get; }

        public ICommand DeleteCommand { get; }

        public UserItemViewModel(User user, IDatabaseService databaseService, Action<UserItemViewModel> onDeleted)
        {
            _user = user;
            _databaseService = databaseService;
            _onDeleted = onDeleted;

            ToggleRoleCommand = new Command(async () => await OnToggleRoleAsync());
            ToggleBlockCommand = new Command(async () => await OnToggleBlockAsync());
            DeleteCommand = new Command(async () => await OnDeleteAsync());
        }

        // הוספה או הסרה של הרשאת מנהל
        private async Task OnToggleRoleAsync()
        {
            string newRole = _user.Role == "Admin" ? "Registered" : "Admin";

            if (await _databaseService.UpdateUserRoleAsync(_user.Id, newRole))
            {
                _user.Role = newRole;
                OnPropertyChanged(nameof(RoleText));
                OnPropertyChanged(nameof(RoleButtonText));
            }
            else
            {
                await ShowAlertAsync("שגיאה", "עדכון ההרשאה נכשל", "אישור");
            }
        }

        // חסימה או ביטול חסימה
        private async Task OnToggleBlockAsync()
        {
            bool isBlocked = !_user.IsBlocked;

            if (await _databaseService.SetUserBlockedAsync(_user.Id, isBlocked))
            {
                _user.IsBlocked = isBlocked;
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(BlockButtonText));
            }
            else
            {
                await ShowAlertAsync("שגיאה", "עדכון החסימה נכשל", "אישור");
            }
        }

        private async Task OnDeleteAsync()
        {
            bool confirm = await ShowConfirmAsync("מחיקת משתמש",
                $"למחוק את {Username}? גם המורים והשיעורים שלו יימחקו.", "מחק", "ביטול");
            if (!confirm) return;

            if (await _databaseService.DeleteUserAsync(_user.Id))
                _onDeleted(this);
            else
                await ShowAlertAsync("שגיאה", "מחיקת המשתמש נכשלה", "אישור");
        }
    }
}
