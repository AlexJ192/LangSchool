using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ExamSessionNotifier : Window
{
    public ExamSessionNotifier()
    {
        InitializeComponent();
        var viewModel = new ExamSessionNotifierViewModel(new ExamSessionService(new CourseCsvRepository()));
        DataContext = viewModel;
        viewModel.LoadSessions();
    }

    private void SendNotificationButton_Click(object? sender, RoutedEventArgs e)
    {
    }
}
