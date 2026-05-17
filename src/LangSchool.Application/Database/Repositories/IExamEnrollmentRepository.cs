using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long courseId);
    public List<Student> GetStudentsEnrolledInExam(long examId);
    public List<ExamEnrollment> GetExamEnrollments(long examId);
    public void UpdateExamEnrollment(ExamEnrollment enrollment);
}
