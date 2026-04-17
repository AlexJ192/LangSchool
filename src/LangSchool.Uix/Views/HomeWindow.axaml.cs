using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public abstract partial class HomeWindow : Window
{
    protected readonly long UserId;

    protected HomeWindow(long userId)
    {
        UserId = userId;
    }

    protected void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
    }
}