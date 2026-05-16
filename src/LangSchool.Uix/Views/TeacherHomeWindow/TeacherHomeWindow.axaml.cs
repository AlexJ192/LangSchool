using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class TeacherHomeWindow : Window
{
    private long _userId;
    public TeacherHomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        DataContext = new TeacherHomeWindowViewModel(_userId);
    }

    private async void MyExamsButton_Click(object? sender, RoutedEventArgs e)
    {
        var examSessionOverview = new ExamSessionOverview(_userId);
        await examSessionOverview.ShowDialog(this);
    }

    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId);
        await window.ShowDialog(this);
    }

    private async void ConfirmExamButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentGroupViewModel examGroup })
        {
            return;
        }

        bool confirmed = await ConformationDialog.ShowAsync(
            this,
            title: "Potvrda ispita",
            message: $"Da li ste sigurni da želite da potvrdite ispit za {examGroup.Exam.Language} ({examGroup.Exam.ExamDateTime})?");

        if (!confirmed || DataContext is not TeacherHomeWindowViewModel viewModel)
        {
            return;
        }

        viewModel.ConfirmExam(examGroup.Exam.Id);
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        this.Close();
    }
}
