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
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly CourseService _courseService;
    private readonly StudentService _studentService;
    private StudentViewModel? _selectedStudent;
    private readonly Course _course;
    private readonly bool _canBeUpdated;
    private readonly EmailService _emailService;
    private readonly long _teacherId;

    public CourseDetailsWindow(
        Course course, 
        long teacherId, 
        EmailService? emailService = null, 
        StudentService? studentService = null,
        CourseService? courseService = null)
    {
        _course = course;
        _enrollmentService = new CourseEnrollmentService();
        _studentService = studentService ?? new StudentService();
        _courseService = courseService ?? new CourseService();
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
        AceptEnrollmentButton.IsVisible = _canBeUpdated;
        RejectEnrollmentButton.IsVisible = _canBeUpdated;
        AceptEnrollmentButton.IsEnabled = !_canBeUpdated;
        RejectEnrollmentButton.IsEnabled = !_canBeUpdated;
        PenalizeButton.IsVisible = (_course.Status != CourseStatus.Finished);
        PenalizeButton.IsEnabled = (_course.Status != CourseStatus.Finished);
    }

    private void LoadStudents()
    {
        try
        {
            var allStudents = _enrollmentService.GetCourseEnrolledStudents(_course.Id);
            IEnumerable<StudentViewModel> students = Enumerable.Empty<StudentViewModel>();
            foreach (var student in allStudents)
            {
                var enrollment = _enrollmentService.GetEnrollment(student.Id, _course.Id);
                if (enrollment.Status == CourseEnrollmentStatus.Deleted ||
                    enrollment.Status == CourseEnrollmentStatus.Withdrawn) continue;
                students = students.Append(new StudentViewModel(student, enrollment));
            }
            StudentsDataGrid.ItemsSource = students;
            ClearSelection();
        }
        catch (Exception e)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju studenata: {e.Message}");
            
            Exception? current = e;

            int level = 0;

            while (current != null)
            {
                Console.WriteLine("==============");
                Console.WriteLine($"LEVEL: {level}");
                Console.WriteLine($"TYPE: {current.GetType().FullName}");
                Console.WriteLine($"MESSAGE: {current.Message}");
                Console.WriteLine("STACK TRACE:");
                Console.WriteLine(current.StackTrace);

                current = current.InnerException;
                level++;
            }
        }
    }

    private async void PenalizeButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var result = await InputDialog.ShowAsync(
                this,
                "Dodavanje penalnog boda",
                "Razlog");

            if (result != null)
            {
                _emailService.SendPenalizedMessage(_teacherId, _selectedStudent.Id, _course.Id, result);
                _studentService.PenalizeStudent(_selectedStudent.Id);
            }
            LoadStudents();
            
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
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
                _courseService.RejectStudentFromCourse(_teacherId, _selectedStudent.Id, _course.Id, result);
            }
            LoadStudents();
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
            if (await ConformationDialog.ShowAsync(
                    this, "Prihvatanje prijave", "Da li ste sigurni da zelite da prihvatite prijavu?"))
            {
                await _emailService.SendAcceptedEnrollmentMessage(_teacherId, _selectedStudent.Id, _course.Id);
                _courseService.AcceptStudentToCourse(_teacherId, _selectedStudent.Id, _course.Id);
            }
            LoadStudents();
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }

    private void HandleStudentSelection(object? sender, SelectionChangedEventArgs e)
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