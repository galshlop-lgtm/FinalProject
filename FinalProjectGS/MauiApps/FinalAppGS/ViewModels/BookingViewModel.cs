namespace ViewModels
{
    public class BookingViewModel : BaseViewModel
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

        public BookingViewModel()
        {
            Title = "קביעת שיעור";
            Description = "בחירת מורה ומועד לשיעור.";
        }
    }
}
