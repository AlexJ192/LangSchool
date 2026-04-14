using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow
{
    public DirectorHomeWindow(long userId) : base(userId)
    {
        InitializeComponent();
    }
    
    private async void CreateTeacher_Click(object? sender, RoutedEventArgs e)
    {
        CreateTeacherWindow teacher = new CreateTeacherWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void UpdateTeacher_Click(object? sender, RoutedEventArgs e)
    {
        UpdateTeacherWindow teacher = new UpdateTeacherWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void DeleteTeacher_Click(object? sender, RoutedEventArgs e)
    {
        DeleteTeacherWindow teacher = new DeleteTeacherWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void ReleaseTeacher_Click(object? sender, RoutedEventArgs e)
    {
        ReleaseTeacherWindow teacher = new ReleaseTeacherWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void SearchTeachers_Click(object? sender, RoutedEventArgs e)
    {
        SearchTeachersWindow teacher = new SearchTeachersWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void ClassroomCountConfig_Click(object? sender, RoutedEventArgs e)
    {
        var window = new ClassroomConfigWindow();
        await window.ShowDialog(this);
    }
}
