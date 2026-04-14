using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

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
        string email = EmailTextBox.Text ?? "";
        string password = PasswordTextBox.Text ?? "";

        var authResult = _userRepository.AuthenticateUser(email, password);

        if (authResult != null)
        {
            long userId = authResult.Value.Id;
            Role role = authResult.Value.Role;

            Window homeWindow = role switch
            {
                Role.Student => new StudentHomeWindow(userId),
                Role.Teacher => new TeacherHomeWindow(userId),
                Role.Director => new DirectorHomeWindow(userId),
                Role.Deleted => new LogInForm(),
                _ => throw new InvalidOperationException($"Unknown role: {role}")
            };
            
            homeWindow.Show();
            this.Close();
        }
        else
        {
            ErrorMessageTextBlock.Text = "Neispravan email ili lozinka.";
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
