using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;

namespace LangSchool.Uix.Views;

public partial class StudentHomeWindow : Window
{
    private readonly long _userId;
    private readonly PostDbRepository _postRepository;

    public StudentHomeWindow(long userId, PostDbRepository? postRepository = null)
    {
        InitializeComponent();
        _userId = userId;
        _postRepository = postRepository ?? new PostDbRepository();
    }

    private void PostsButton_Click(object? sender, RoutedEventArgs e)
    {
        PostsWindow profileWindow = new PostsWindow(_userId, _postRepository);
        profileWindow.Show();
        Close();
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