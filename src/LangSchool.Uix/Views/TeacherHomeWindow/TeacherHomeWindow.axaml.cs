using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class TeacherHomeWindow : Window
{
    private long _userId;
    public TeacherHomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        DataContext = new TeacherHomeWindowViewModel();
    }

    private async void MyExamsButton_Click(object? sender, RoutedEventArgs e)
    {
        var examSessionOverview = new ExamSessionOverview(_userId);
        await examSessionOverview.ShowDialog(this);
    }

    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId);
        await window.ShowDialog(this);
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        this.Close();
    }
}
