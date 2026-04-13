using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class TeacherHomeWindow : HomeWindow
{
    public TeacherHomeWindow(long userId) : base(userId)
    {
        InitializeComponent();
        SessionManager.Initialize(userId);
    }
}
