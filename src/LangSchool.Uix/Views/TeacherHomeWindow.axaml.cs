using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class TeacherHomeWindow : Window
{
    private long _userId;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly StudentService _studentService;
    private readonly EmailService _emailService;
    private readonly CourseEnrollmentService _enrollmentService;
    public TeacherHomeWindow(long userId, ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, ICourseEnrollmentRepository enrollmentRepository)
    {
        InitializeComponent();
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _enrollmentRepository = enrollmentRepository;
        DataContext = new TeacherHomeWindowViewModel(_userId);
        UpdateActiveSessionsHeaderVisibility();
    }
    private async void MyExamsButton_Click(object? sender, RoutedEventArgs e)
    {
        var examSessionOverview = new ExamSessionOverview(_userId);
        await examSessionOverview.ShowDialog(this);
    }
    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _enrollmentRepository, _userId, false, false);
        var window = new CourseOverviewWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void ConfirmExamButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentGroupViewModel examGroup }) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda ispita", message: $"Da li ste sigurni da želite da potvrdite ispit za {examGroup.Exam.Language} ({examGroup.Exam.ExamDateTime})?");
        if (!confirmed || DataContext is not TeacherHomeWindowViewModel viewModel) return;
        viewModel.ConfirmExam(examGroup.Exam.Id);
        UpdateActiveSessionsHeaderVisibility();
    }
    private async void StartExamButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentGroupViewModel examGroup }) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Pokretanje ispita", message: $"Da li ste sigurni da želite da pokrenete ispit za {examGroup.Exam.Language} ({examGroup.Exam.ExamDateTime})?");
        if (!confirmed || DataContext is not TeacherHomeWindowViewModel viewModel) return;
        try
        {
            viewModel.StartExam(examGroup.Exam.Id);
            UpdateActiveSessionsHeaderVisibility();
        }
        catch (InvalidOperationException ex)
        {
            ErrorDialog.ShowError(this, ex.Message);
        }
    }
    private async void FinishExamButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentGroupViewModel examGroup }) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Završetak ispita", message: $"Da li ste sigurni da želite da završite ispit za {examGroup.Exam.Language} ({examGroup.Exam.ExamDateTime})?");
        if (!confirmed || DataContext is not TeacherHomeWindowViewModel viewModel) return;
        try
        {
            viewModel.FinishExam(examGroup.Exam.Id);
            UpdateActiveSessionsHeaderVisibility();
        }
        catch (InvalidOperationException ex)
        {
            ErrorDialog.ShowError(this, ex.Message);
        }
    }
    private void CompleteGradingButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentGroupViewModel examGroup }) return;
        if (DataContext is not TeacherHomeWindowViewModel viewModel) return;
        List<ExamEnrollmentGrade> grades = new();
        foreach (ExamEnrollmentViewModel enrollment in examGroup.Enrollments)
        {
            if (!enrollment.TryBuildGrade(out ExamEnrollmentGrade? grade, out string? errorMessage) || grade is null)
            {
                ErrorDialog.ShowError(this, errorMessage ?? "Unesite sve bodove pre završetka ocenjivanja.");
                return;
            }
            grades.Add(grade);
        }
        try
        {
            viewModel.CompleteExamGrading(examGroup.Exam.Id, grades);
            UpdateActiveSessionsHeaderVisibility();
        }
        catch (Exception ex)
        {
            ErrorDialog.ShowError(this, ex.Message);
        }
    }

    private async void RemoveStudentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamEnrollmentViewModel enrollment }) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Izbaci studenta", message: $"Da li ste sigurni da želite da izbacite studenta {enrollment.StudentFullName}?");
        if (!confirmed || DataContext is not TeacherHomeWindowViewModel viewModel) return;
        try
        {
            viewModel.RemoveStudent(enrollment.StudentId);
            UpdateActiveSessionsHeaderVisibility();
        }
        catch (Exception ex)
        {
            ErrorDialog.ShowError(this, ex.Message);
        }
    }
    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        this.Close();
    }
    private void ClosingCoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _enrollmentRepository, _userId, false, false);
        var closingCoursesWindow = new CourseClosingWindow(viewModel);
        closingCoursesWindow.Show();
    }
    private void UpdateActiveSessionsHeaderVisibility()
    {
        if (DataContext is not TeacherHomeWindowViewModel viewModel)
        {
            ActiveSessionsHeader.IsVisible = false;
            return;
        }
        ActiveSessionsHeader.IsVisible = viewModel.EnrollmentDashboard.ActiveExams.Count > 0;
    }
}
