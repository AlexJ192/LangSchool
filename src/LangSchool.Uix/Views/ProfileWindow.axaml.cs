using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ProfileWindow : Window
{
    private readonly ProfileViewModel _viewModel;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly StudentService _studentService;
    private readonly EmailService _emailService;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;

    public ProfileWindow(long studentId,ICourseService courseService, ITeacherService teacherService, ICourseEnrollmentRepository enrollmentRepository, StudentService? studentService = null)
    {
        InitializeComponent();
        _courseService = courseService;
        _teacherService = teacherService;
        _enrollmentRepository = enrollmentRepository;
        var service= studentService ?? Injector.CreateInstance<StudentService>();
        _viewModel = new ProfileViewModel(service, studentId);
        DataContext = _viewModel;
        this.Opened += (_, _) => SetUpPage();
    }
    private void SetUpPage()
    {
        FirstNameBox.Text = _viewModel.Name;
        LastNameBox.Text = _viewModel.Surname;
        BirthDatePicker.SelectedDate = _viewModel.DateOfBirth;
        PhoneBox.Text = _viewModel.PhoneNumber;
        EmailBox.Text = _viewModel.Email;
        PasswordBox.Text = _viewModel.Password;
        GenderBox.SelectedIndex = (int)_viewModel.Gender;
        EducationBox.SelectedIndex = (int)_viewModel.EducationLevel;
        GenderBox.IsEnabled = _viewModel.IsGenderEnabled;
        PenaltyPointsBox.Text = _viewModel.PenaltyPoints.ToString();
    }
    private void SaveChangesButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Name = FirstNameBox.Text ?? "";
        _viewModel.Surname = LastNameBox.Text ?? "";
        _viewModel.DateOfBirth = BirthDatePicker.SelectedDate?.DateTime ?? DateTime.Today;
        _viewModel.PhoneNumber = PhoneBox.Text ?? "";
        _viewModel.Email = EmailBox.Text ?? "";
        _viewModel.Password = PasswordBox.Text ?? "";
        _viewModel.Gender = UserViewModel.GetGenderFromDisplay(GenderBox);
        _viewModel.EducationLevel = (EducationLevel)EducationBox.SelectedIndex;
        
        if (_viewModel.Save())
        {
            new ProfileWindow(_viewModel.StudentId, _courseService, _teacherService, _enrollmentRepository).Show();
            Close();
        }
        else
        {
            UserViewModel.ShowStatusMessage(StatusMessage, _viewModel.ErrorMessage, isError: true);
        }
    }
    private void DeleteProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.DeleteProfile())
        {
            NavigateToLogin();
        }
        else
        {
            UserViewModel.ShowStatusMessage(StatusMessage, _viewModel.ErrorMessage, isError: true);
        }
    }

    private void HomeButton_Click(object? sender, RoutedEventArgs e)
    {
        new StudentHomeWindow(_viewModel.StudentId, _courseService, _teacherService,_studentService,_enrollmentService,_emailService, _enrollmentRepository).Show();
        Close();
    }
    private void LogoutButton_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();
    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _viewModel.StudentId, true, false);
        var window = new CourseOverviewWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void ExamButton_Click(object? sender, RoutedEventArgs e)
    {
        var examOverview = new ExamSessionOverview(new ExamSessionOverviewViewModel(_viewModel.StudentId, true, false));
        await examOverview.ShowDialog(this);
    }
}