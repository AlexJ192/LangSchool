using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamEnrollmentService
{
    private readonly IExamEnrollmentRepository _repository;
    private readonly ExamSessionService _examSessionService;

    public ExamEnrollmentService(
        IExamEnrollmentRepository repository,
        ExamSessionService? examSessionService = null)
    {
        _repository = repository;
        _examSessionService = examSessionService ?? new ExamSessionService();
    }

    public Dictionary<ExamSession, List<ExamEnrollment>> GetEnrollmentsForExamsInNextFiveDays(long? teacherId = null)
    {
        DateTime today = DateTime.Today;
        DateTime fiveDaysFromNow = today.AddDays(5);

        List<ExamSession> upcomingExams = _examSessionService.GetAll(teacherId)
            .Where(exam => exam.ExamDateTime >= today &&
                           exam.ExamDateTime <= fiveDaysFromNow &&
                           !exam.IsCancelled())
            .ToList();

        Dictionary<ExamSession, List<ExamEnrollment>> result = new();
        foreach (ExamSession exam in upcomingExams)
        {
            result[exam] = _repository.GetExamEnrollments(exam.Id);
        }

        return result;
    }

    public void ConfirmExam(long examId)
    {
        List<ExamEnrollment> enrollments = _repository.GetExamEnrollments(examId);
        foreach (ExamEnrollment enrollment in enrollments.Where(enrollment => enrollment.IsPending()))
        {
            enrollment.Accept();
            _repository.UpdateExamEnrollment(enrollment);
        }
    }

    public void GradeExam(long examId, IReadOnlyCollection<ExamEnrollmentGrade> grades)
    {
        List<ExamEnrollment> enrollments = _repository.GetExamEnrollments(examId);
        if (grades.Count != enrollments.Count)
        {
            throw new InvalidOperationException("Morate oceniti sve prijavljene studente.");
        }

        Dictionary<long, ExamEnrollmentGrade> gradesByStudentId = grades.ToDictionary(grade => grade.StudentId);
        foreach (ExamEnrollment enrollment in enrollments)
        {
            if (!gradesByStudentId.TryGetValue(enrollment.StudentId, out ExamEnrollmentGrade? grade))
            {
                throw new InvalidOperationException($"Nedostaje ocena za studenta sa ID-jem {enrollment.StudentId}.");
            }

            enrollment.GradeExam(grade);
            _repository.UpdateExamEnrollment(enrollment);
        }
    }
}
