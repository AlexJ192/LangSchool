using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ICourseEnrollmentQueryRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    List<long> GetCourseEnrollmentIds(long courseId);
    List<Student?> GetCourseEnrollmentStudents(long courseId);
    List<Course?> GetStudentCourses(long studentId);
    List<long> GetStudentCoursesIds(long studentId);
    CourseEnrollmentStatus? GetCourseEnrollmentStatus(long studentId, long courseId);
    List<Course> GetCoursesWithPendingEnrollments(long teacherId);
    List<Course> GetCoursesWithActiveEnrollments(long studentId);
    List<Course> GetCompletedCourseEnrollments(long studentId);
    bool HasActiveCourseEnrollment(long studentId);
    public List<CourseEnrollment> GetAllEnrollments();
}