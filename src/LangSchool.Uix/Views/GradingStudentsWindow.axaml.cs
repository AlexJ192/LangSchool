using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class GradingStudentsWindow : Window
{
    private readonly ICourseEnrollmentService _enrollmentService;
    private readonly StudentService _studentService;
    private readonly ICourseClosureService _courseClosureService;
    private readonly ICourseQueryService _courseQueryService;
    private StudentViewModel? _selectedStudent;
    private readonly ICourseService _courseService;
    private readonly CourseViewModel _course;

    public GradingStudentsWindow(CourseViewModel course, long teacherId, ICourseService courseService, StudentService? studentService = null, ICourseQueryService? courseQueryService = null, ICourseEnrollmentService? enrollmentService = null)
    {
        _course = course;
        _enrollmentService = Injector.CreateInstance<ICourseEnrollmentService>();
        _studentService = studentService ?? Injector.CreateInstance<StudentService>();
        _courseService = courseService;
        _courseClosureService = new CourseClosureService(new CourseCsvRepository());
        _courseQueryService = courseQueryService;
        InitializeComponent();
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        LanguageBlock.Text = _course.Language;
        LanguageLevelBlock.Text = _course.LanguageLevel.ToString();
        StartDateBlock.Text = _course.StartDateDisplay;
        DurationBlock.Text = _course.DurationInWeeks.ToString();
        WayOfTeachingBlock.Text = _course.OnlineDisplay;
        LoadStudents();
        GradeStudentButton.IsEnabled = false;
    }

    private void LoadStudents()
    {
        try
        {
            var allStudents = _enrollmentService.GetCourseEnrolledStudents(_course.Id);
            IEnumerable<StudentViewModel> students = Enumerable.Empty<StudentViewModel>();
            bool allGraded = true;
            foreach (var student in allStudents)
            {
                var enrollment = _enrollmentService.GetEnrollment(student.Id, _course.Id);
                if (enrollment == null) continue;
                if (enrollment.Grade == 0) allGraded = false;
                students = students.Append(new StudentViewModel(student, enrollment));
            }
            StudentsDataGrid.ItemsSource = students;
            ClearSelection();
            FinishCourseClosingButton.IsEnabled = allGraded;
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

    private async void GradeStudentButton_Click(object? sender, RoutedEventArgs e)
    {
        var gradingForm = new GradingForm();

        int grade = await gradingForm.ShowDialog<int>(this);

        _enrollmentService.GradeStudent(_selectedStudent.Id, _course.Id, grade);

        LoadStudents();
    }
    private void ClearSelection()
    {
        _selectedStudent = null;
        StudentsDataGrid.SelectedItem = null;
        GradeStudentButton.IsEnabled = false;
    }

    private async void FinishCourseClosingButton_Click(object? sender, RoutedEventArgs e)
    {
        var closingViewModel = new CourseClosingViewModel(_course.Id, _courseQueryService, _courseClosureService);
        var closingForm = new CourseClosingForm(closingViewModel);
        bool result = await closingForm.ShowDialog<bool>(this);
        if (!result) return;
        _courseClosureService.FinishCourse(_course.Id);
        Close();
    }
}