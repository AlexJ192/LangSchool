using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class RateTeacherWindow : Window
{
    private readonly TeacherRatingService _ratingService;
    private readonly long _studentId;
    private readonly long _courseId;
    private readonly string _courseName;
    private readonly Action _onSuccess;
    private int _selectedRating;

    public RateTeacherWindow()
    {
        InitializeComponent();
    }
    public RateTeacherWindow(TeacherRatingService ratingService, long studentId, long courseId, string courseName, Action onSuccess)
    {
        InitializeComponent();
        _ratingService = ratingService;
        _studentId = studentId;
        _courseId = courseId;
        _courseName = courseName;
        _onSuccess = onSuccess;
        CourseInfo.Text = courseName;
        RatingSlider.ValueChanged += RatingSlider_ValueChanged;
        _selectedRating = (int)RatingSlider.Value;
    }
    private void RatingSlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        _selectedRating = (int)e.NewValue;
        RatingValue.Text = $"{_selectedRating} / 10";
        if (_selectedRating <= 3) RatingValue.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E74C3C"));
        else if (_selectedRating <= 6) RatingValue.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#F39C12"));
        else RatingValue.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#27AE60"));
        HideError();
    }
    private async void SubmitButton_Click(object? sender, RoutedEventArgs e)
    {
        try {
            _ratingService.RateTeacher(_studentId, _courseId, _selectedRating);
            var dialog = new Window { Title = "Uspešno", Width = 350, Height = 160, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
            var stackPanel = new StackPanel { Margin = new Thickness(20), Spacing = 16 };
            stackPanel.Children.Add(new TextBlock { Text = "Hvala na izdvojenom vremenu! Vaša ocena je zabeležena.", TextWrapping = Avalonia.Media.TextWrapping.Wrap, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center });
            var okButton = new Button { Content = "U redu", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Padding = new Thickness(20, 8) };
            okButton.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#06402B"));
            okButton.Foreground = Avalonia.Media.Brushes.White;
            okButton.CornerRadius = new Avalonia.CornerRadius(6);
            okButton.Click += (_, _) => dialog.Close();
            stackPanel.Children.Add(okButton);
            dialog.Content = stackPanel;
            await dialog.ShowDialog(this);
            _onSuccess?.Invoke();
            Close();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => Close();
    private void ShowError(string message)
    {
        ErrorMessage.Text = message;
        ErrorMessage.IsVisible = true;
    }
    private void HideError()
    {
        ErrorMessage.IsVisible = false;
    }

    
}

