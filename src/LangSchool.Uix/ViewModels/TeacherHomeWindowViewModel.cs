using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class TeacherHomeWindowViewModel : BaseViewModel
{
    public ExamEnrollmentDashboardViewModel EnrollmentDashboard { get; }

    public TeacherHomeWindowViewModel()
    {
        var enrollmentRepository = new EnrollmentDbRepository();
        var examEnrollmentService = new ExamEnrollmentService(enrollmentRepository);
        var studentService = new StudentService(enrollmentRepository: enrollmentRepository);

        EnrollmentDashboard = new ExamEnrollmentDashboardViewModel(examEnrollmentService, studentService);
        EnrollmentDashboard.Load();
    }
}
