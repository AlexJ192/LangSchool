using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;

namespace LangSchool.Uix.Views;

public partial class StudentHomeWindow : Window
{
    private readonly long _userId;

    public StudentHomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
    }

    private void ProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        ProfileWindow profileWindow = new ProfileWindow(_userId);
        profileWindow.Show();
        Close();
    }

    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId, true);
        await window.ShowDialog(this);
    }

    private async void ExamButton_Click(object? sender, RoutedEventArgs e)
    {
        ExamSessionOverview examOverview = new ExamSessionOverview(_userId, true);
        await examOverview.ShowDialog(this);
    }
}