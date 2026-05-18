using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseDetailsWindow : Window
{
    private readonly CourseEnrollmentService _courseEnrollmentService;
    private StudentViewModel? _selectedStudent;
    private readonly Course _course;
    private readonly bool _canBeUpdated;
    private readonly EmailService _emailService;
    private readonly long _teacherId;

    public CourseDetailsWindow(Course course, long teacherId, EmailService? emailService = null)
    {
        _course = course;
        _courseEnrollmentService = new CourseEnrollmentService();
        _canBeUpdated = _course.CanBeUpdated;
        _emailService = emailService ?? new EmailService();
        _teacherId = teacherId;
        InitializeComponent();
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        LanguageBlock.Text = _course.Language;
        LanguageLevelBlock.Text = _course.LanguageLevel.ToString();
        StartDateBlock.Text = _course.StartDate.ToString();
        DurationBlock.Text = _course.DurationInWeeks.ToString();
        WayOfTeachingBlock.Text = _course.IsOnline ? "Online" : "Uzivo";
        LoadStudents();
        AceptEnrollmentButton.IsVisible = _canBeUpdated;
        RejectEnrollmentButton.IsVisible = _canBeUpdated;
        AceptEnrollmentButton.IsEnabled = !_canBeUpdated;
        RejectEnrollmentButton.IsEnabled = !_canBeUpdated;
        PenalizeButton.IsVisible = !(_course.Status == CourseStatus.Finished);
        PenalizeButton.IsEnabled = !(_course.Status == CourseStatus.Finished);
    }

    private void LoadStudents()
    {
        try
        {
            var allStudents = _courseEnrollmentService.GetCourseEnrolledStudents(_course.Id);
            StudentsDataGrid.ItemsSource = allStudents.Select(s => new StudentViewModel(s));
            ClearSelection();
        }
        catch (Exception e)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju studenata: {e.Message}");
        }
    }

    private void PenalizeButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private async void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var result = await InputDialog.ShowAsync(
                this,
                "Reject Reservation",
                "Reason");

            if (result != null)
            {
                _emailService.SendDeclinedEnrollmentMessage(_teacherId, _selectedStudent.Id, _course.Id, result);
            }
            else
            {
                _courseEnrollmentService.RejectStudentEnrollment(_selectedStudent.Id);
                LoadStudents();
            }
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }

    private async void AceptEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            await _emailService.SendAcceptedEnrollmentMessage(_teacherId, _selectedStudent.Id, _course.Id);
            _courseEnrollmentService.AcceptStudentEnrollment(_selectedStudent.Id);
            LoadStudents();
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }

    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e)
    {
        _selectedStudent = StudentsDataGrid.SelectedItem as StudentViewModel;
        AceptEnrollmentButton.IsEnabled = true;
        RejectEnrollmentButton.IsEnabled = true;
        PenalizeButton.IsEnabled = true;
    }

    private void ClearSelection()
    {
        StudentsDataGrid.SelectedItem = null;
        AceptEnrollmentButton.IsEnabled = false;
        RejectEnrollmentButton.IsEnabled = false;
        PenalizeButton.IsEnabled = false;
    }
}
// page for details of a course