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

    public CourseDetailsWindow(Course course)
    {
        _course = course;
        _courseEnrollmentService = new CourseEnrollmentService();
        _canBeUpdated = _course.CanBeUpdated;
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

    private void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            // TODO: Add boxes for reasons on why course enrollment is rejected
            //       and handle sending a message
            _courseEnrollmentService.RejectStudentEnrollment(_selectedStudent.Id);
            LoadStudents();
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }

    private void AceptEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            // TODO: Handle sending a message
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
    }

    private void ClearSelection()
    {
        StudentsDataGrid.SelectedItem = null;
        AceptEnrollmentButton.IsEnabled = false;
        RejectEnrollmentButton.IsEnabled = false;
    }
}