using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : Window
{
    public DirectorHomeWindow(long userId)
    {
        InitializeComponent();
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
}
