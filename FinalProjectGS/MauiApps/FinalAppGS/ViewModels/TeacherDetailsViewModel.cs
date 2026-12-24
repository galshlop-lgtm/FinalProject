namespace ViewModels
{
    public class TeacherDetailsViewModel : BaseViewModel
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

        public TeacherDetailsViewModel()
        {
            Title = "פרטי מורה";
            Description = "הצגת פרטי המורה ותחום ההוראה שלו.";
        }
    }
}
