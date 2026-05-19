using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class TeacherHomeWindowViewModel : BaseViewModel
{
    public ExamEnrollmentDashboardViewModel EnrollmentDashboard { get; }

    public TeacherHomeWindowViewModel()
    {
        var examEnrollmentRepository = new ExamEnrollmentDbRepository();
        var examEnrollmentService = new ExamEnrollmentService(examEnrollmentRepository);
        var studentRepository = new StudentDbRepository();
        var studentService = new StudentService(studentRepository);

        EnrollmentDashboard = new ExamEnrollmentDashboardViewModel(examEnrollmentService, studentService);
        EnrollmentDashboard.Load();
    }
}
