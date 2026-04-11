using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow
{
    public DirectorHomeWindow(long userId) : base(userId)
    {
        InitializeComponent();
    }
}
