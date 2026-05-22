using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace LangSchool.Uix.Views;

public partial class GradingForm : Window
{
    public int SelectedRating { get; private set; }

    public GradingForm()
    {
        InitializeComponent();
    }

    private void RatingButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            SelectedRating = int.Parse(button.Tag!.ToString()!);

            Close(SelectedRating);
        }
    }
}