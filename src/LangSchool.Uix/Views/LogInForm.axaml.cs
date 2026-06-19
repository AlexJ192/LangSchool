using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class LogInForm : Window
{
    private readonly LoginViewModel _viewModel;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseService _courseService;
    private readonly ITeacherService _teacherService;
    private readonly StudentService _studentService;           
    private readonly CourseEnrollmentService _enrollmentService; 
    private readonly EmailService _emailService;
    private readonly TopStudentsNotificationService _topStudentsService;
    private readonly IClassroomConfigService _classroomConfigService;

    public LogInForm()
    {
        InitializeComponent();
        _enrollmentRepository = Injector.CreateInstance<ICourseEnrollmentRepository>();
        _studentService = Injector.CreateInstance<StudentService>();      
        
        _enrollmentService = Injector.CreateInstance<CourseEnrollmentService>();       
        _emailService = Injector.CreateInstance<EmailService>(); 
        _viewModel = new LoginViewModel(new UserDbRepository());
        _courseService = new CourseService(new CourseCsvRepository());
        _teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
        _classroomConfigService = new ClassroomConfigService(new CourseCsvRepository());
        DataContext = _viewModel;
        EmailTextBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(LoginViewModel.Email)) { Source = _viewModel });
        PasswordTextBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(LoginViewModel.Password)) { Source = _viewModel });
        _topStudentsService = Injector.CreateInstance<TopStudentsNotificationService>();
    }
    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Email = EmailTextBox.Text ?? "";
        _viewModel.Password = PasswordTextBox.Text ?? "";
        if (!_viewModel.Authenticate())
        {
            ShowError(_viewModel.ErrorMessage);
            return;
        }
        var (userId, role, isDeleted,isBlocked) = _viewModel.AuthResult!.Value;
        if (isDeleted || isBlocked)
        {
            ShowError("Vaš nalog je deaktiviran. Kontaktirajte administraciju.");
            return;
        }
        Window homeWindow = role switch
        {
            Role.Student => new StudentHomeWindow(userId, _courseService, _teacherService, _studentService, _enrollmentService, _emailService, _enrollmentRepository),
            Role.Teacher => new TeacherHomeWindow(userId, _courseService, _teacherService, _studentService, _enrollmentService, _emailService, _enrollmentRepository),
            Role.Director => new DirectorHomeWindow(userId, _courseService, _teacherService, _studentService, _enrollmentService, _emailService, _enrollmentRepository,_topStudentsService,_classroomConfigService),
            _ => throw new InvalidOperationException($"Unknown role: {role}")
        };
        homeWindow.Show();
        Close();
    }

    private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        RegisterForm registerForm = new RegisterForm();
        await registerForm.ShowDialog(this);
        this.Close();
    }
    
    private void ShowError(string message)
    {
        ErrorMessageTextBlock.Text = message;
        ErrorMessageTextBlock.IsVisible = true;
    }
}
