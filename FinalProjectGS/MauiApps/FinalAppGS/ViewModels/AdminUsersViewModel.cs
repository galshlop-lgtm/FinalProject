using System.Collections.ObjectModel;
using Services;

namespace ViewModels
{
    // מסך ניהול המשתמשים של המנהל
    public class AdminUsersViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        // אוסף שמעדכן את המסך אוטומטית בכל הוספה או הסרה של שורה
        public ObservableCollection<UserItemViewModel> Users { get; } = new();

        // השירות מוזרק דרך הבנאי (Constructor Injection)
        public AdminUsersViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "ניהול משתמשים";
        }

        // טעינת כל המשתמשים מהמסד בכל כניסה למסך
        public async Task LoadUsersAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            var users = await _databaseService.GetAllUsersAsync();

            Users.Clear();
            foreach (var user in users)
                Users.Add(new UserItemViewModel(user, _databaseService, OnUserDeleted));

            IsLoading = false;
        }

        // הסרת השורה מהמסך אחרי שהמשתמש נמחק מהמסד
        private void OnUserDeleted(UserItemViewModel item)
        {
            Users.Remove(item);
        }
    }
}
