namespace LangSchool.Application.Database.Repositories;

public interface IGradingRepository
{
    public void GradeStudent(long studentId, long courseId, int grade);
    void RejectStudentCourseEnrollment(long studentId);
    void AcceptStudentCourseEnrollment(long studentId);
}