using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModels
{
    // מחלקת בסיס לכל ה-ViewModels שמממשת את INotifyPropertyChanged
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        private bool _isLoading;
        private string _title = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // הצגת הודעה למשתמש
        protected static async Task ShowAlertAsync(string title, string message, string cancel)
        {
            await Shell.Current.DisplayAlertAsync(title, message, cancel);
        }

        // הצגת שאלת אישור. מחזירה true אם המשתמש אישר
        protected static async Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel)
        {
            return await Shell.Current.DisplayAlertAsync(title, message, accept, cancel);
        }
    }
}
