using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class TeacherHomeWindow : HomeWindow
{
    public TeacherHomeWindow(long userId) : base(userId)
    {
        //InitializeComponent();
    }

    private async void MyExamsButton_Click(object? sender, RoutedEventArgs e)
    {
        var examSessionOverview = new ExamSessionOverview(UserId);
        await examSessionOverview.ShowDialog(this);
    }

    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(UserId);
        await window.ShowDialog(this);
    }
}
