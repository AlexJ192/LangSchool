using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class StudentHomeWindow : HomeWindow
{
    public StudentHomeWindow(long userId) : base(userId)
    {
        InitializeComponent();
    }
}
