using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class ExamSessionNotificationsWindow : Window
{
    private readonly ExamSessionNotificationService _notificationService;
    private List<ExamSessionViewModel> _sessions = [];

    public ExamSessionNotificationsWindow()
    {
        InitializeComponent();
        _notificationService = new ExamSessionNotificationService(new ExamSessionService(new CourseCsvRepository()), new ExamEnrollmentDbRepository());
        LoadSessions();
    }

    private void LoadSessions()
    {
        _sessions = _notificationService.GetAllSessions()
            .Select(session => new ExamSessionViewModel(session, showActions: false))
            .ToList();

        SessionsList.ItemsSource = _sessions;
    }

    private async void SendNotificationButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session })
        {
            return;
        }

        await _notificationService.SendNotificationToExamStudents(session.Id, ShowStatusMessage);
    }

    private void ShowStatusMessage(string message, bool isError)
    {
        StatusMessage.Text = message;
        StatusMessage.Foreground = isError
            ? new SolidColorBrush(Color.Parse("#E74C3C"))
            : new SolidColorBrush(Color.Parse("#27AE60"));
        StatusMessage.IsVisible = true;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
