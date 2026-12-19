using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FinalAppGS.Models;
using FinalAppGS.Services;

namespace FinalAppGS.ViewModels;

public sealed class LoginViewModel : INotifyPropertyChanged
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(); }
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

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    // השירות מוזרק דרך הבנאי (Constructor Injection)
    public LoginViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("register"));
    }

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש למלא שם משתמש וסיסמה.";
            return;
        }

        User? user = await _databaseService.ValidateUserAsync(Username, Password);

        if (user == null)
        {
            ErrorMessage = "שם משתמש או סיסמה שגויים.";
            return;
        }

        AppSession.CurrentUser = user;
        Password = string.Empty;
        await Shell.Current.GoToAsync("//home");
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
