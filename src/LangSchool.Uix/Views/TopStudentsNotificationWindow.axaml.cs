using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class TopStudentsNotificationWindow : Window
{
    private readonly TopStudentsNotificationViewModel _viewModel;

    public TopStudentsNotificationWindow(TopStudentsNotificationViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        CourseComboBox.SelectionChanged += (s, e) => _viewModel.OnCourseSelected();
        KnowledgePriority.Checked += (s, e) => _viewModel.OnPriorityChanged();
        ActivityPriority.Checked += (s, e) => _viewModel.OnPriorityChanged();
    }

    private async void SendButton_Click(object? sender, RoutedEventArgs e)
    {
        await _viewModel.SendNotificationsAsync();
        ShowStatusMessage(_viewModel.Message, _viewModel.IsError);}

    private void ShowStatusMessage(string message, bool isError)
    {
        StatusMessage.Text = message;
        StatusMessage.Foreground = isError ? new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#E74C3C")) : new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#27AE60"));
        StatusMessage.IsVisible = true;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();

   
}