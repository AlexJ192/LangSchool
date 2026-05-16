using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class TeacherHomeWindowViewModel : BaseViewModel
{
    private readonly ExamEnrollmentService _examEnrollmentService;
    private readonly ExamSessionService _examSessionService;
    public ExamEnrollmentDashboardViewModel EnrollmentDashboard { get; }

    public TeacherHomeWindowViewModel(long teacherId)
    {
        var enrollmentRepository = new EnrollmentDbRepository();
        _examEnrollmentService = new ExamEnrollmentService(enrollmentRepository);
        _examSessionService = new ExamSessionService();
        var studentService = new StudentService(enrollmentRepository: enrollmentRepository);

        EnrollmentDashboard = new ExamEnrollmentDashboardViewModel(_examEnrollmentService, studentService, teacherId);
        EnrollmentDashboard.Load();
    }

    public void ConfirmExam(long examId)
    {
        _examEnrollmentService.ConfirmExam(examId);
        _examSessionService.Confirm(examId);
        EnrollmentDashboard.Load();
    }

    public void StartExam(long examId)
    {
        _examSessionService.Start(examId);
        EnrollmentDashboard.Load();
    }
}
