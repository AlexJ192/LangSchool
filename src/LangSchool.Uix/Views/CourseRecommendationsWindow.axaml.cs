using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;
namespace LangSchool.Uix.Views;
public partial class CourseRecommendationsWindow : Window {
    private readonly ICourseService _courseService;
    private readonly ICourseEnrollmentService _courseEnrollmentService;
    private readonly long _studentId;
    private readonly ObservableCollection<CourseRecommendation> _recommendations;
    private readonly Action _onEnrollSuccess;
    public CourseRecommendationsWindow() {
        InitializeComponent();
    }
    public CourseRecommendationsWindow(ICourseService courseService, long studentId, List<CourseRecommendation> recommendations, Action onEnrollSuccess,ICourseEnrollmentService courseEnrollmentService) {
        InitializeComponent();
        _courseService = courseService;
        _courseEnrollmentService = courseEnrollmentService; 
        _studentId = studentId;
        _onEnrollSuccess = onEnrollSuccess;
        _recommendations = new ObservableCollection<CourseRecommendation>(recommendations);
        RecommendationsList.ItemsSource = _recommendations;
        EmptyMessage.IsVisible = _recommendations.Count == 0;
    }
   private async void EnrollButton_Click(object? sender, RoutedEventArgs e) {
    if (sender is Button btn && btn.Tag is long courseId)
    { try {
            _courseEnrollmentService.RequestCourseEnrollment(_studentId, courseId);
            var dialog = new Window { Title = "Uspešna prijava", Width = 300, Height = 150, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
            var stackPanel = new StackPanel { Margin = new Thickness(20), Spacing = 16 };
            stackPanel.Children.Add(new TextBlock { Text = "Uspešno ste se prijavili na kurs.", TextWrapping = Avalonia.Media.TextWrapping.Wrap, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center });
            var okButton = new Button { Content = "U redu", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Padding = new Thickness(20, 8) };
            okButton.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#06402B"));
            okButton.Foreground = Avalonia.Media.Brushes.White;
            okButton.CornerRadius = new Avalonia.CornerRadius(6);
            okButton.Click += (_, _) => dialog.Close();
            stackPanel.Children.Add(okButton);
            dialog.Content = stackPanel;
            await dialog.ShowDialog(this);
            _onEnrollSuccess?.Invoke();
            Close();
        }catch (Exception ex) {
            var errorDialog = new Window { Title = "Greška", Width = 300, Height = 150, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
            var errorStackPanel = new StackPanel { Margin = new Thickness(20), Spacing = 16 };
            errorStackPanel.Children.Add(new TextBlock 
            { Text = ex.Message, TextWrapping = Avalonia.Media.TextWrapping.Wrap, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center });
            var errorOkButton = new Button 
            { Content = "U redu", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Padding = new Thickness(20, 8) };
            errorOkButton.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#06402B"));
            errorOkButton.Foreground = Avalonia.Media.Brushes.White;
            errorOkButton.CornerRadius = new Avalonia.CornerRadius(6);
            errorOkButton.Click += (_, _) => errorDialog.Close();
            errorStackPanel.Children.Add(errorOkButton);
            errorDialog.Content = errorStackPanel;
            await errorDialog.ShowDialog(this);
        }
    }
}
private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();
}