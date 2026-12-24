namespace ViewModels
{
    public class LessonsViewModel : BaseViewModel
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

        public LessonsViewModel()
        {
            Title = "השיעורים שלי";
            Description = "הצגת מועדי השיעורים ומצבם.";
        }
    }
}
