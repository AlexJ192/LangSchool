using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;

namespace LangSchool.Uix.Views;

public partial class RegisterForm : Window
{
    private readonly PostDbRepository _postRepository;

    public RegisterForm(PostDbRepository? postRepository = null)
    {
        InitializeComponent();
        _postRepository = postRepository ?? new PostDbRepository();
    }

    private void CancleButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm logInForm = new LogInForm();
        logInForm.Show();
        this.Close();
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
}