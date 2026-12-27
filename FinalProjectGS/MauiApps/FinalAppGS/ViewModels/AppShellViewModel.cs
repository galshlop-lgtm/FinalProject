using System.Windows.Input;
using Models;

namespace ViewModels
{
    // קובע אילו פריטים מוצגים בתפריט לפי רמת ההרשאה של המשתמש
    public class AppShellViewModel : BaseViewModel
    {
        public bool IsGuest => AppSession.IsGuest;

        public bool IsLoggedIn => AppSession.IsLoggedIn;

        public bool IsAdmin => AppSession.IsAdmin;

        // שורת הסטטוס: שם המשתמש המחובר והתפקיד שלו
        public string StatusText => AppSession.CurrentUser == null
            ? "אורח"
            : $"מחובר: {AppSession.CurrentUser.Username} ({AppSession.CurrentUser.RoleText})";

        public ICommand LogoutCommand { get; }

        public AppShellViewModel()
        {
            LogoutCommand = new Command(async () => await OnLogoutAsync());

            AppSession.SessionChanged += OnSessionChanged;
        }

        // עדכון התפריט. קודם מציגים את הפריטים המותרים ורק אחר כך מסתירים את האחרים, כדי שתמיד יהיה מסך פתוח
        private void OnSessionChanged()
        {
            if (AppSession.IsLoggedIn)
            {
                OnPropertyChanged(nameof(IsLoggedIn));
                OnPropertyChanged(nameof(IsAdmin));
                OnPropertyChanged(nameof(IsGuest));
            }
            else
            {
                OnPropertyChanged(nameof(IsGuest));
                OnPropertyChanged(nameof(IsAdmin));
                OnPropertyChanged(nameof(IsLoggedIn));
            }

            OnPropertyChanged(nameof(StatusText));
        }

        // התנתקות: איפוס המשתמש המחובר, סגירת התפריט וחזרה לדף הפתיחה
        private async Task OnLogoutAsync()
        {
            Shell.Current.FlyoutIsPresented = false;
            AppSession.CurrentUser = null;
            await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
