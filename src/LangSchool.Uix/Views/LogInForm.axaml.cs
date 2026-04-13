using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;

namespace LangSchool.Uix.Views;

public partial class LogInForm : Window
{
    private readonly UserDbRepository _userRepository;

    public LogInForm()
    {
        InitializeComponent();
        _userRepository = new UserDbRepository();
    }

    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        string username = UsernameTextBox.Text ?? "";
        string password = PasswordTextBox.Text ?? "";

        long? userId = _userRepository.GetIdByCredentials(username, password);

        if (userId != null)
        {
            StudentHomeWindow homeWindow = new StudentHomeWindow(userId.Value);
            homeWindow.Show();
            this.Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravno korisničko ime ili lozinka.";
            ErrorMessageTextBlock.IsVisible = true;
        }
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        RegisterForm registerForm = new RegisterForm();
        registerForm.Show();
        this.Close();
    }
}
