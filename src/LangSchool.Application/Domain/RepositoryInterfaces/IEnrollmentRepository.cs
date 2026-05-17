using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long courseId);
    List<long> GetCourseEnrollmentIds(long courseId);
    List<Student?> GetCourseEnrollmentStudents(long courseId);
    List<Course?> GetStudentCourses(long studentId);
    List<long> GetStudentCoursesIds(long studentId);
    void RejectStudentCourseEnrollment(long studentId);
    void AcceptStudentCourseEnrollment(long studentId);
}