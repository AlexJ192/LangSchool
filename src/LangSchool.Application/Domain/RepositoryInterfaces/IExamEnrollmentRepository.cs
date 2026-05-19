using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamEnrollmentRepository
{
    public List<ExamEnrollment> GetExamEnrollments(long examId);
    public List<Student> GetStudentsEnrolledInExam(long examId);
}
