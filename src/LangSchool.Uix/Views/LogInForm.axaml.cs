using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class LogInForm : Window
{
    private readonly LoginViewModel _viewModel;

    public LogInForm()
    {
        InitializeComponent();
        _viewModel = new LoginViewModel(new UserDbRepository());
        DataContext = _viewModel;
        EmailTextBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(LoginViewModel.Email)) { Source = _viewModel });
        PasswordTextBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(LoginViewModel.Password)) { Source = _viewModel });
    }

    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Email = EmailTextBox.Text ?? "";
        _viewModel.Password = PasswordTextBox.Text ?? "";
        if (!_viewModel.Authenticate())
        {
            ShowError(_viewModel.ErrorMessage);
            return;
        }
        var (userId, role, isDeleted, isBlocked) = _viewModel.AuthResult!.Value;
        if (isDeleted || isBlocked)
        {
            ShowError("Vaš nalog je deaktiviran. Kontaktirajte administraciju.");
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
        Close();
    }

    private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        RegisterForm registerForm = new RegisterForm();
        await registerForm.ShowDialog(this);
        this.Close();
    }
    
    private void ShowError(string message)
    {
        ErrorMessageTextBlock.Text = message;
        ErrorMessageTextBlock.IsVisible = true;
    }
}
