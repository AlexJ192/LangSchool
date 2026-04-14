using Avalonia.Controls;

namespace LangSchool.Uix.Views;

public partial class ErrorDialog : Window
{
    public static void ShowError(Window owner, string message)
    {
        var dialog = new Window
        {
            Title = "Greška",
            Width = 360,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };
        var panel = new StackPanel { Margin = new Avalonia.Thickness(24), Spacing = 16 };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap, FontSize = 14 });
        var closeButton = new Button { Content = "U redu", Padding = new Avalonia.Thickness(16, 8) };
        closeButton.Click += (_, __) => dialog.Close();
        panel.Children.Add(closeButton);
        dialog.Content = panel;
        dialog.ShowDialog(owner);
    }
}

public partial class ConformationDialog : Window
{
    public static Task<bool> ShowAsync(Window owner, string title, string message)
    {
        var dialogCompletitionSource = new TaskCompletionSource<bool>();
        var dialog = new Window
        {
            Title = title,
            Width = 380,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };
        var panel = new StackPanel { Margin = new Avalonia.Thickness(24), Spacing = 16 };
        panel.Children.Add(new TextBlock
        {
            Text = message,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            FontSize = 14
        });
        var buttonBlock = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 12 };
        var yesButton = new Button { Content = "Da", Padding = new Avalonia.Thickness(16, 8) };
        var noButton = new Button { Content = "Ne", Padding = new Avalonia.Thickness(16, 8) };
        yesButton.Click += (_, _) =>
        {
            dialogCompletitionSource.SetResult(true);
            dialog.Close();
        };
        noButton.Click += (_, _) =>
        {
            dialogCompletitionSource.SetResult(false);
            dialog.Close();
        };
        buttonBlock.Children.Add(yesButton);
        buttonBlock.Children.Add(noButton);
        panel.Children.Add(buttonBlock);
        dialog.Content = panel;
        dialog.ShowDialog(owner);
        return dialogCompletitionSource.Task;
    }
}