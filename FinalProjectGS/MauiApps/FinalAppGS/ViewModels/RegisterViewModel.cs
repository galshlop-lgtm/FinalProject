using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FinalAppGS.Models;
using FinalAppGS.Services;

namespace FinalAppGS.ViewModels;

public sealed class RegisterViewModel : INotifyPropertyChanged
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(); }
    }

    public string FullName
    {
        get => _fullName;
        set { _fullName = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public ICommand RegisterCommand { get; }

    // השירות מוזרק דרך הבנאי (Constructor Injection)
    public RegisterViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    private async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;

        // בדיקת תקינות: כל השדות הם שדות חובה
        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש למלא את כל השדות.";
            return;
        }

        if (await _databaseService.DoesUserExistAsync(Username))
        {
            ErrorMessage = "שם המשתמש כבר קיים במערכת.";
            return;
        }

        var user = new User
        {
            Username = Username.Trim(),
            FullName = FullName.Trim(),
            Email = Email.Trim()
        };

        bool isSuccess = await _databaseService.RegisterUserAsync(user, Password);

        if (!isSuccess)
        {
            ErrorMessage = "ההרשמה נכשלה. נסו שוב.";
            return;
        }

        await Shell.Current.DisplayAlertAsync("הצלחה", "החשבון נוצר בהצלחה. אפשר להתחבר.", "אישור");
        await Shell.Current.GoToAsync("..");
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
