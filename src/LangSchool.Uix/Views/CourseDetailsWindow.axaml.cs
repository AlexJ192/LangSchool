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
    private readonly EnrollmentService _enrollmentService;
    private StudentViewModel? _selectedStudent;
    private readonly Course _course;

    public CourseDetailsWindow(Course course)
    {
        _course = course;
        _enrollmentService = new EnrollmentService();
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
    }

    private void LoadStudents()
    {
        try
        {
            var allStudents = _enrollmentService.GetCourseEnrolledStudents(_course.Id);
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

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void AceptEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e)
    {
        _selectedStudent = StudentsDataGrid.SelectedItem as StudentViewModel;
    }

    private void ClearSelection()
    {
        StudentsDataGrid.SelectedItem = null;
    }
}