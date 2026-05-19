using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamEnrollmentRepository
{
    public List<ExamEnrollment> GetExamEnrollments(long examId);
}
