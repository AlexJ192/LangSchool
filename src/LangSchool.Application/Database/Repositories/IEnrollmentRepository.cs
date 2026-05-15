using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long courseId);
    List<long> GetCourseEnrollmentIds(long courseId);
    List<long> GetExamEnrollmentIds(long examId);
    List<Student?> GetCourseEnrollmentStudents(long courseId);
    List<Student?> GetExamEnrollmentStudents(long examId);
    List<Course?> GetStudentCourses(long studentId);
    List<long> GetStudentCoursesIds(long studentId);
}