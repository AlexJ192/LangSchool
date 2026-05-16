using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class StudentHomeWindow : Window
{
    private readonly long _userId;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly CourseService _courseService;
    private ObservableCollection<CourseViewModel> _activeCourses;
    
    public StudentHomeWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        _enrollmentRepository = new EnrollmentDbRepository();
        _courseService = new CourseService(new CourseDbRepository());
        LoadActiveCourses();
    }

    private void LoadActiveCourses()
    {
        var activeCourses = _enrollmentRepository.GetActiveCourses(_userId);
        _activeCourses = new ObservableCollection<CourseViewModel>();
        foreach (var course in activeCourses)
        {
            var vm = new CourseViewModel(course);
            var canRequest = CanRequestWithdrawal(course);
            vm.CanRequestWithdrawal = canRequest;
            var withdrawalRepo = new WithdrawalDbRepository();
            var hasPending = withdrawalRepo.HasPendingRequest(_userId, course.Id);
            vm.HasPendingWithdrawal = hasPending;
            
            _activeCourses.Add(vm);
        }
        ActiveCoursesList.ItemsSource = _activeCourses;
        NoActiveCoursesMessage.IsVisible = _activeCourses.Count == 0;
    }
    
    private bool CanRequestWithdrawal(Course course)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (course.StartDate > today) return false;
        if (course.EndDate < today) return false;
        var daysSinceStart = (today.DayNumber - course.StartDate.DayNumber);
        if(daysSinceStart<7)return false;
        var withdrawalRepo = new WithdrawalDbRepository();
        return !withdrawalRepo.HasPendingRequest(_userId, course.Id);
    }

    private async void RequestWithdrawalButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long courseId)
        {
            var courseVm = _activeCourses.FirstOrDefault(c => c.Id == courseId);
            if (courseVm == null) return;
            var withdrawalService = new WithdrawalService(
                new WithdrawalDbRepository(),
                new CourseDbRepository(),
                new StudentDbRepository(),
                new EnrollmentDbRepository());
            var dialog = new WithdrawalSurveyWindow(
                withdrawalService, 
                _userId, 
                courseId, 
                $"{courseVm.Language} {courseVm.LanguageLevel}",
                () =>
                {
                    LoadActiveCourses();
                });  
            await dialog.ShowDialog(this);
        }
    }
    private void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId, true);
        window.Show();
    }
    private async void ExamButton_Click(object? sender, RoutedEventArgs e)
    {
        var examOverview = new ExamSessionOverview(_userId, true);
        await examOverview.ShowDialog(this);
    }
    private void ProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        var profileWindow = new ProfileWindow(_userId);
        profileWindow.Show();
        
    }
    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        var loginForm = new LogInForm();
        loginForm.Show();
       Close();
    }
    
}