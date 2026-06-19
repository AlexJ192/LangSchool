using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Pdf;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;
namespace LangSchool.Uix.Views;

public partial class DirectorHomeWindow : HomeWindow
{
    private long _userId;
    private readonly ICourseService _courseService;
    private readonly IClassroomConfigService _classroomConfigService;
    private readonly ITeacherService _teacherService;
    private readonly StudentService _studentService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly EmailService _emailService;
    private readonly ExamSessionService _examSessionService;
    private readonly TopStudentsNotificationService _topStudentsService;
    public DirectorHomeWindow(long userId, ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, ICourseEnrollmentRepository enrollmentRepository,TopStudentsNotificationService topStudentsService, IClassroomConfigService classroomConfigService, ExamSessionService? examSessionService = null) : base(userId) {
        InitializeComponent();
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _enrollmentRepository = enrollmentRepository;
        _classroomConfigService = classroomConfigService;
        _topStudentsService = topStudentsService;
        _examSessionService = examSessionService ?? new ExamSessionService(new CourseCsvRepository());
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
        var viewModel = new ClassroomConfigViewModel(_classroomConfigService);
        var window = new ClassroomConfigWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void BlockedStudentsButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new BlockedStudentsWindow();
        await window.ShowDialog(this);
    }
    private async void TopStudentNotificationButton_Click(object? sender, RoutedEventArgs e)
    {
        var viewModel = new TopStudentsNotificationViewModel(_topStudentsService);
        var window = new TopStudentsNotificationWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var viewModel = new CourseOverviewViewModel(_courseService, _teacherService, _studentService, _enrollmentService, _emailService, _userId, false, true);
        var window = new CourseOverviewWindow(viewModel);
        await window.ShowDialog(this);
    }
    private async void CreateExamButton_Click(object? sender, RoutedEventArgs e) {
        var viewModel = new ExamSessionOverviewViewModel( _userId, false, true);
        var window = new ExamSessionOverview( viewModel);
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotifierButton_Click(object? sender, RoutedEventArgs e) {
        var window = new ExamSessionNotifier();
        await window.ShowDialog(this);
    }
    private async void ExamSessionNotificationsButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new ExamSessionNotificationsWindow();
        await window.ShowDialog(this);
    }
    private async void GenerateCourseQualityReport_Click(object? sender, RoutedEventArgs e)
    {
        await GenerateAndSendReportAsync(
            dataFetchAction: () =>
            {
                var service = new CourseQualityReportDataService(new CourseDbRepository(), new StudentPerformanceRepository(), new TeacherRatingDbRepository(), new WithdrawalDbRepository());
                return service.GetCourseQualityReportData();
            },
            pdfBuilder: new CourseQualityPdfBuilder(),
            fileNamePrefix: "KvalitetKurseva",
            successMessageTitle: "Uspešno generisan izveštaj o kvalitetu",
            purpose: "kvalitetu kurseva"
        );
    }
    private async void GenerateExamSuccessReport_Click(object? sender, RoutedEventArgs e)
    {
        await GenerateAndSendReportAsync<ExamSuccessReportDto>(
            dataFetchAction: () =>
            {
                var service = new ExamSuccessReportDataService(new ExamSessionDbRepository(), new ExamEnrollmentDbRepository());
                return service.GetExamSuccessReportData();
            },
            pdfBuilder: new ExamSuccessReportPdfBuilder(),
            fileNamePrefix: "UspesnostIspita",
            successMessageTitle: "Uspešno generisan izveštaj o uspešnosti na ispitima",
            purpose: "uspešnosti na ispitima"
        );
    }

    private async Task GenerateAndSendReportAsync<TData>(
        Func<TData> dataFetchAction,
        IPdfBuilder<TData> pdfBuilder,
        string fileNamePrefix,
        string successMessageTitle,
        string purpose)
    {
        try
        {
            var pdfBytes = await Task.Run(() =>
            {
                var reportData = dataFetchAction();
                return pdfBuilder.Build(reportData);
            });

            string directorEmail = "director@langschool.com";
            string fileName = $"Izvestaj_{fileNamePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            await _emailService.SendReportEmail(directorEmail, pdfBytes, fileName, purpose);

            PopupWindow.ShowMessage(this, successMessageTitle,
                $"Izveštaj je uspešno poslat na Vaš mejl: '{directorEmail}'");
        }
        catch (Exception ex)
        {
            ErrorDialog.ShowError(this, $"Greška pri generisanju izveštaja: {ex.Message}");
        }
    }
    
    private async void GenerateSystemActivityReportButton_Click(object? sender, RoutedEventArgs e) {
        try
        {
            var languageStatsService = new LanguageStatsService(new CourseDbRepository(), new CourseEnrollmentQueryRepository(), new ExamEnrollmentDbRepository(), new ExamSessionDbRepository(), new StudentDbRepository());
            var systemActivityDataService = new SystemActivityDataService(languageStatsService, new MonthlyCourseStatsService(languageStatsService));
            var reportData = systemActivityDataService.GetSystemActivityReport();
            var pdfBuilder = new SystemActivityPdfBuilder();
            var pdfBytes = pdfBuilder.Build(reportData);
            string directorEmail = "director@langschool.com";
            var emailService = Injector.CreateInstance<EmailService>();
            string fileName = $"Izvestaj_AktivnostiSistema_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await emailService.SendReportEmail(directorEmail, pdfBytes, fileName, "aktivnosti sistema");
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);
            await File.WriteAllBytesAsync(filePath, pdfBytes);
            PopupWindow.ShowMessage(this, "Uspešno generisan izveštaj", $"Izveštaj je sačuvan na desktop: {fileName} i poslat je na Vas mejl: 'director@example.com'");
        }catch (Exception ex) {
            ErrorDialog.ShowError(this, $"Greška pri generisanju izveštaja: {ex.Message}");
        } 
    }

    private async void GeneratePenaltyPointsReportButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var penaltyPointsService = new PenaltyPointsReportService();
            var reportData = penaltyPointsService.GetPenaltyPointsReportData();
            var pdfBuilder = new PenaltyPointsPdfBuilder();
            var pdfBytes = pdfBuilder.Build(reportData);
            string directorEmail = "director@langschool.com";
            var emailService = new EmailService();
            string fileName = $"Izvestaj_PenalnihPoenaKurseva_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await emailService.SendReportEmail(directorEmail, pdfBytes, fileName, "penalnih poena");
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);
            await File.WriteAllBytesAsync(filePath, pdfBytes);
            PopupWindow.ShowMessage(this, "Uspešno generisan izveštaj", $"Izveštaj je sačuvan na desktop: {fileName} i poslat je na Vas mejl: 'director@example.com'");
        }catch (Exception ex) {
            ErrorDialog.ShowError(this, $"Greška pri generisanju izveštaja: {ex.Message}");
        } 
    }
}
