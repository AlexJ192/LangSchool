using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow
{
    private long _userId;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    public DirectorHomeWindow(long userId,ICourseService courseService, ITeacherService teacherService, ICourseEnrollmentRepository enrollmentRepository) : base(userId)
    {
        InitializeComponent();
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _enrollmentRepository = enrollmentRepository;
    }
    private async void CreateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        CreateTeacherWindow window = new CreateTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void UpdateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        UpdateTeacherWindow window = new UpdateTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void DeleteTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        DeleteTeacherWindow window = new DeleteTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void ReleaseTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        ReleaseTeacherWindow window = new ReleaseTeacherWindow();
        await window.ShowDialog(this);
    }
    private async void SearchTeachersButton_Click(object? sender, RoutedEventArgs e)
    {
        SearchTeachersWindow window = new SearchTeachersWindow();
        await window.ShowDialog(this);
    }
    private async void ClassroomCountConfig_Click(object? sender, RoutedEventArgs e)
    {
        var window = new ClassroomConfigWindow();
        await window.ShowDialog(this);
    }
    private async void BlockedStudentsButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new BlockedStudentsWindow();
        await window.ShowDialog(this);
    }
    private async void TopStudentNotificationButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new TopStudentsNotificationWindow();
        await window.ShowDialog(this);
    }
    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId,  _courseService, _teacherService, _enrollmentRepository, isStudent: false, isDirector: true);
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotifierButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new ExamSessionNotifier();
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotificationsButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new ExamSessionNotificationsWindow();
        await window.ShowDialog(this);
    }
}
