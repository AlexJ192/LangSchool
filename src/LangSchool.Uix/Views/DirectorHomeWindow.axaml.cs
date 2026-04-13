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
        CreateTeacherHomeWindow teacher = new CreateTeacherHomeWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void UpdateTeacher_Click(object? sender, RoutedEventArgs e)
    {
        UpdateTeacherHomeWindow teacher = new UpdateTeacherHomeWindow();
        await teacher.ShowDialog(this);
    }
    
    private async void DeleteTeacher_Click(object? sender, RoutedEventArgs e)
    {
        DeleteTeacherHomeWindow teacher = new DeleteTeacherHomeWindow();
        await teacher.ShowDialog(this);
    }
}
