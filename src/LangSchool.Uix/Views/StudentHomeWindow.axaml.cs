using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;
namespace LangSchool.Uix.Views;
public partial class StudentHomeWindow : Window {
    private readonly long _userId;
    private readonly ICourseQueryService _queryService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseEnrollmentQueryRepository _enrollmentQueryRepository;
    private ObservableCollection<CourseViewModel> _activeCourses;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly TeacherRatingService _ratingService;
    private readonly EmailService _emailService;
    private readonly  ICourseEnrollmentService  _enrollmentService;
    private readonly StudentService _studentService;
    private readonly CourseRecommendationService _recommendationService;
    private ObservableCollection<CourseViewModel> _completedCourses;
    public StudentHomeWindow( long userId, ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, ICourseEnrollmentRepository enrollmentRepository, ICourseQueryService? courseQueryService=null, ICourseEnrollmentQueryRepository? courseEnrollmentQueryRepository=null) {
        InitializeComponent();
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _enrollmentRepository = enrollmentRepository;
        _queryService=courseQueryService ?? new CourseQueryService();
        _enrollmentQueryRepository=_enrollmentQueryRepository ?? new CourseEnrollmentQueryRepository();
        _ratingService = new TeacherRatingService(new TeacherRatingDbRepository(), new CourseDbRepository(), new CourseEnrollmentQueryRepository());
        _recommendationService = new CourseRecommendationService(new CourseDbRepository());
        LoadCourses();
    }
    private void LoadCourses() {
        LoadActiveCourses();
        LoadCompletedCourses();
    }
    private void LoadActiveCourses() {
        var activeCourses = _enrollmentQueryRepository.GetCoursesWithActiveEnrollments(_userId);
        _activeCourses = new ObservableCollection<CourseViewModel>();
        var withdrawalRepository = new WithdrawalDbRepository();
        foreach (var course in activeCourses) {
            var courseDto = _queryService.GetCourseById(course.Id);
            if (courseDto == null) continue;
            var viewModel = new CourseViewModel(courseDto,_teacherService);
            viewModel.CanRequestWithdrawal = CanRequestWithdrawal(course);
            viewModel.HasPendingWithdrawal = withdrawalRepository.HasPendingRequest(_userId, course.Id);
            _activeCourses.Add(viewModel);
        }
        ActiveCoursesList.ItemsSource = _activeCourses;
        NoActiveCoursesMessage.IsVisible = _activeCourses.Count == 0;
    }
    private void LoadCompletedCourses() {
        var completedCourses = _enrollmentQueryRepository.GetCompletedCourseEnrollments(_userId);
        _completedCourses = new ObservableCollection<CourseViewModel>();
        var ratingRepo = new TeacherRatingDbRepository();
        foreach (var course in completedCourses) {
            var courseDto = _queryService.GetCourseById(course.Id);
            if (courseDto == null) continue;
            var viewModel = new CourseViewModel(courseDto,_teacherService);
            viewModel.CanRateTeacher = !ratingRepo.HasRated(_userId, course.Id);
            viewModel.CanGetRecommendations = true;
            _completedCourses.Add(viewModel);
        }
        CompletedCoursesList.ItemsSource = _completedCourses;
        NoCompletedCoursesMessage.IsVisible = _completedCourses.Count == 0;
    }
    private bool CanRequestWithdrawal(Course course) {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (course.StartDate > today) return false;
        if (course.EndDate < today) return false;
        var daysSinceStart = (today.DayNumber - course.StartDate.DayNumber);
        if (daysSinceStart < 7) return false;
        var withdrawalRepository = new WithdrawalDbRepository();
        return !withdrawalRepository.HasPendingRequest(_userId, course.Id);
    }
    private async void RequestWithdrawalButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button btn && btn.Tag is long courseId) {
            var courseViewModel = _activeCourses.FirstOrDefault(c => c.Id == courseId);
            if (courseViewModel == null) return;
            var withdrawalService = new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentQueryRepository());
            var dialog = new WithdrawalSurveyWindow(withdrawalService, _userId, courseId, $"{courseViewModel.Language} {courseViewModel.LanguageLevel}", () => { LoadActiveCourses(); });
            await dialog.ShowDialog(this);
        }
    }
    private void CoursesButton_Click(object? sender, RoutedEventArgs e) {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _userId, true, false);
        var window = new CourseOverviewWindow(viewModel);
        window.Show();
    }
    private async void ExamButton_Click(object? sender, RoutedEventArgs e){
        var examOverview = new ExamSessionOverview(new ExamSessionOverviewViewModel(_userId, true));
        await examOverview.ShowDialog(this);
    }
    private void ProfileButton_Click(object? sender, RoutedEventArgs e) {
        var profileWindow = new ProfileWindow(_userId, _courseService, _teacherService, _enrollmentRepository);
        profileWindow.Show();
    }
    private void LogoutButton_Click(object? sender, RoutedEventArgs e) {
        var loginForm = new LogInForm();
        loginForm.Show();
        Close();
    }
    private async void RateTeacherButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button btn && btn.Tag is long courseId) {
            var course = _completedCourses.FirstOrDefault(course => course.Id == courseId);
            if (course == null) return;
            var dialog = new RateTeacherWindow(_ratingService, _userId, courseId, $"{course.Language} {course.LanguageLevel}", () => LoadActiveCourses());
            await dialog.ShowDialog(this);
        }
    }
    private async void ShowRecommendationsButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button btn && btn.Tag is long courseId) {
            var course = _completedCourses.FirstOrDefault(course => course.Id == courseId);
            if (course == null) return;
            var courseRepository = new CourseDbRepository();
            var fullCourse = courseRepository.GetById(courseId);
            if (fullCourse == null) return;
            var recommendations = _recommendationService.GetRecommendationsForCompletedCourse(fullCourse);
            var dialog = new CourseRecommendationsWindow(_courseService, _userId, recommendations, () => LoadActiveCourses(),_enrollmentService);
            await dialog.ShowDialog(this);
        }
    }
    private async void CancelWithdrawalRequestButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button btn && btn.Tag is long courseId) {
            try {
                var withdrawalService = new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentQueryRepository());
                withdrawalService.CancelWithdrawalRequest(_userId, courseId);
                LoadActiveCourses();
                UserViewModel.ShowStatusMessage(StatusMessage, "Zahtev za odustajanje je uspešno otkazan.", false);
            }
            catch (Exception ex) {UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);}
        }
    }
    private void ExamEnrollmentButton_Click(object? sender, RoutedEventArgs e) {
        var window = new ExamEnrollmentWindow(_userId);
        window.Show();
    }
    private void MyExamsEnrollmentButton_Click(object? sender, RoutedEventArgs e) {
        var window = new MyExamsEnrollmentWindow(_userId);
        window.Show();
    }
}
