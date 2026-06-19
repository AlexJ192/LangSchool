using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class TeacherHomeWindowViewModel : BaseViewModel
{
    private readonly ExamEnrollmentService _examEnrollmentService;
    private readonly ExamSessionService _examSessionService;
    private readonly StudentService _studentService;
    public ExamEnrollmentDashboardViewModel EnrollmentDashboard { get; }

    public TeacherHomeWindowViewModel(long teacherId)
    {
        var examEnrollmentRepository = Injector.CreateInstance<IExamEnrollmentRepository>();
        _examEnrollmentService = new ExamEnrollmentService(new CourseCsvRepository(), examEnrollmentRepository);
        _examSessionService = new ExamSessionService(new CourseCsvRepository());
        _studentService = new StudentService(examEnrollmentRepository: examEnrollmentRepository);

        EnrollmentDashboard = new ExamEnrollmentDashboardViewModel(_examEnrollmentService, _studentService, teacherId);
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

    public void FinishExam(long examId)
    {
        _examSessionService.Finish(examId);
        EnrollmentDashboard.Load(gradingExamId: examId);
    }

    public void CompleteExamGrading(long examId, IReadOnlyCollection<ExamEnrollmentGrade> grades)
    {
        _examEnrollmentService.GradeExam(examId, grades);
        _examSessionService.Grade(examId);
        EnrollmentDashboard.Load();
    }

    public void RemoveStudent(long studentId)
    {
        _studentService.DeleteStudent(studentId);
        EnrollmentDashboard.Load();
    }
}
