using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;
namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow {
    private long _userId;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly StudentService _studentService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly EmailService _emailService;
    private readonly TopStudentsNotificationService _topStudentsService;
    public DirectorHomeWindow(long userId, ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, ICourseEnrollmentRepository enrollmentRepository,TopStudentsNotificationService topStudentsService) : base(userId) {
        InitializeComponent();
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _enrollmentRepository = enrollmentRepository;
        _topStudentsService = topStudentsService;
    }
    private async void CreateTeacherButton_Click(object? sender, RoutedEventArgs e) {
        CreateTeacherWindow window = new CreateTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void UpdateTeacherButton_Click(object? sender, RoutedEventArgs e) {
        UpdateTeacherWindow window = new UpdateTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void DeleteTeacherButton_Click(object? sender, RoutedEventArgs e) {
        DeleteTeacherWindow window = new DeleteTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void ReleaseTeacherButton_Click(object? sender, RoutedEventArgs e) {
        ReleaseTeacherWindow window = new ReleaseTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void SearchTeachersButton_Click(object? sender, RoutedEventArgs e) {
        SearchTeachersWindow window = new SearchTeachersWindow();
        await window.ShowDialog(this);
    }
    private async void ClassroomCountConfig_Click(object? sender, RoutedEventArgs e) {
        var viewModel = new ClassroomConfigViewModel(_courseService);
        var window = new ClassroomConfigWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void BlockedStudentsButton_Click(object? sender, RoutedEventArgs e) {
        var window = new BlockedStudentsWindow();
        await window.ShowDialog(this);
    }
    private async void TopStudentNotificationButton_Click(object? sender, RoutedEventArgs e) {
        var viewModel = new TopStudentsNotificationViewModel(_topStudentsService);
        var window = new TopStudentsNotificationWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e) {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _userId, false, true);
        var window = new CourseOverviewWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotifierButton_Click(object? sender, RoutedEventArgs e) {
        var window = new ExamSessionNotifier();
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotificationsButton_Click(object? sender, RoutedEventArgs e) {
        var window = new ExamSessionNotificationsWindow();
        await window.ShowDialog(this);
    }
    
    private async void SystemActivityReportButton_Click(object? sender, RoutedEventArgs e) {
        //var window = new SystemActivityReportWindow();
        //await window.ShowDialog(this);
    }
}
