using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseClosingForm : Window
{
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly StudentService _studentService;
    private StudentViewModel? _selectedStudent;
    private readonly Course _course;
    private readonly bool _canBeUpdated;
    private readonly EmailService _emailService;
    private readonly long _teacherId;

    public CourseClosingForm(
        Course course, 
        long teacherId, 
        EmailService? emailService = null, 
        StudentService? studentService = null)
    {
        _course = course;
        _enrollmentService = new CourseEnrollmentService();
        _studentService = studentService ?? new StudentService();
        _canBeUpdated = _course.CanBeUpdated;
        _emailService = emailService ?? new EmailService();
        _teacherId = teacherId;
        _studentService = studentService ?? new StudentService();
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
        GradeStudentButton.IsEnabled = false;
    }

    private void LoadStudents()
    {
        try
        {
            var allStudents = _enrollmentService.GetCourseEnrolledStudents(_course.Id);
            StudentsDataGrid.ItemsSource = allStudents.Select(s => 
                new StudentViewModel(s, _enrollmentService.GetEnrollmentStatus(s.Id, _course.Id)));
            ClearSelection();
        }
        catch (Exception e)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju studenata: {e.Message}");
        }
    }

    private void HandleStudentSelection(object? sender, SelectionChangedEventArgs e)
    {
        _selectedStudent = StudentsDataGrid.SelectedItem as StudentViewModel;
        GradeStudentButton.IsEnabled = true;
    }

    private void GradeStudentButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
    private void ClearSelection()
    {
        StudentsDataGrid.SelectedItem = null;
        GradeStudentButton.IsEnabled = false;
    }
}