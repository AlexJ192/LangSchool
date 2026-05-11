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
            bool isDeleted=authResult.Value.IsDeleted;

            if (isDeleted)
            {
                ErrorMessageTextBlock.Text = "Vaš nalog je deaktiviran. Kontaktirajte administraciju.";
                ErrorMessageTextBlock.IsVisible = true;
                return;
            }

            Window homeWindow = role switch
            {
                Role.Student => new StudentHomeWindow(userId),
                Role.Teacher => new TeacherHomeWindow(userId),
                Role.Director => new DirectorHomeWindow(userId),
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

    private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        RegisterForm registerForm = new RegisterForm();
        await registerForm.ShowDialog(this);
        this.Close();
    }
}
