using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ICourseEnrollmentService
{
    public void RequestCourseEnrollment(long studentId, long courseId);
    public void CancelEnrollmentRequest(long studentId, long courseId);
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId);
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason);
    public List<Student> GetCourseEnrolledStudents(long courseId);
    public CourseEnrollment? GetEnrollment(long studentId, long courseId);
    public void GradeStudent(long studentId, long courseId, int grade);
    public List<Course> GetStudentsCourses(long studentId);
    
}