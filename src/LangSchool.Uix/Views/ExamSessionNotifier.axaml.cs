using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ExamSessionNotifier : Window
{
    public ExamSessionNotifier()
    {
        InitializeComponent();
        var viewModel = new ExamSessionNotifierViewModel(Injector.CreateInstance<ExamSessionService>());
        DataContext = viewModel;
        viewModel.LoadSessions();
    }

    private void SendNotificationButton_Click(object? sender, RoutedEventArgs e)
    {
    }
}
