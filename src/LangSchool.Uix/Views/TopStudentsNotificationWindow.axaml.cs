using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class TopStudentsNotificationWindow : Window
{
    private readonly TopStudentsNotificationService _notificationService;
    private List<Course> _finishedCourses;
    private List<StudentPerformance> _currentTopStudents;


    public TopStudentsNotificationWindow()
    {
        InitializeComponent();
        var enrollmentRepo = new CourseEnrollmentDbRepository();
        var courseRepo = new CourseDbRepository();
        _notificationService = new TopStudentsNotificationService(enrollmentRepo, courseRepo);
        LoadCourses();
        CourseComboBox.SelectionChanged += CourseComboBox_SelectionChanged;
        KnowledgePriority.Checked += Priority_Changed;
        ActivityPriority.Checked += Priority_Changed;
    }

    private void LoadCourses()
    {
        _finishedCourses = _notificationService.GetFinishedCourses();
        var courseItems = _finishedCourses.Select(course => new
                { Id = course.Id, Name = $"{course.Language} {course.LanguageLevel} - {course.StartDate:dd.MM.yyyy}" })
            .ToList();
        CourseComboBox.ItemsSource = courseItems;
        if (courseItems.Count == 0)
        {
            StatusMessage.Text = "Trenutno nema završenih kurseva.";
            StatusMessage.IsVisible = true;
            StatusMessage.Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E74C3C"));
            SendButton.IsEnabled = false;
        }
    }

    private void CourseComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CourseComboBox.SelectedItem != null)
        {
            var selected = (dynamic)CourseComboBox.SelectedItem;
            var courseId = (long)selected.Id;
            bool prioritizeKnowledge = KnowledgePriority.IsChecked == true;
            _currentTopStudents = _notificationService.GetTopStudents(courseId, prioritizeKnowledge);
            TopStudentsList.ItemsSource = _currentTopStudents;
            EmptyStudentsMessage.IsVisible = _currentTopStudents.Count == 0;
            SendButton.IsEnabled = _currentTopStudents.Count > 0;
            StatusMessage.IsVisible = false;
        }
    }

    private void SendButton_Click(object? sender, RoutedEventArgs e)
    {
        if (CourseComboBox.SelectedItem == null)
        {
            ShowStatusMessage("Molimo Vas odaberite kurs.", true);
            return;
        }

        var selected = (dynamic)CourseComboBox.SelectedItem;
        var courseId = (long)selected.Id;
        bool prioritizeKnowledge = KnowledgePriority.IsChecked == true;
        _notificationService.SendCongratulatoryEmailToTopStudents(courseId, prioritizeKnowledge, ShowStatusMessage);
    }

    private void ShowStatusMessage(string message, bool isError)
    {
        StatusMessage.Text = message;
        StatusMessage.Foreground = isError ? new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E74C3C")) : new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#27AE60"));
        StatusMessage.IsVisible = true;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();

    private void Priority_Changed(object? sender, RoutedEventArgs e)
    {
        if (CourseComboBox.SelectedItem != null)
        {
            var selected = (dynamic)CourseComboBox.SelectedItem;
            var courseId = (long)selected.Id;
            bool prioritizeKnowledge = KnowledgePriority.IsChecked == true;
            _currentTopStudents = _notificationService.GetTopStudents(courseId, prioritizeKnowledge);
            TopStudentsList.ItemsSource = _currentTopStudents;
            EmptyStudentsMessage.IsVisible = _currentTopStudents.Count == 0;
            SendButton.IsEnabled = _currentTopStudents.Count > 0;
        }
    }
}