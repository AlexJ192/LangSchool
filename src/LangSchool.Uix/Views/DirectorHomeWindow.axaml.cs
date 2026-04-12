using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow
{
    public DirectorHomeWindow(long userId) : base(userId)
    {
        InitializeComponent();
    }
    
    private void CreateTeacher_Click(object? sender, RoutedEventArgs e)
    {
        var createTeacher = new CreateTeacherHomeWindow();
        createTeacher.Show(); 
        this.Hide();
    }
}
