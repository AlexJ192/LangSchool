using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService
{
    private readonly ICourseEnrollmentRepository _enrollmentService;

    public CourseEnrollmentService(
        ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _enrollmentService = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId)
    {
        List<Student?> students = _enrollmentService.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null && student.IsDeleted == false);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId)
    {
        List<Course?> courses = _enrollmentService.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }

    public void RejectStudentEnrollment(long studentId)
    {
        _enrollmentService.RejectStudentCourseEnrollment(studentId);
    }
    
    public void AcceptStudentEnrollment(long studentId)
    {
        _enrollmentService.AcceptStudentCourseEnrollment(studentId);
    }

    public CourseEnrollmentStatus GetEnrollmentStatus(long studentId, long courseId)
    {
        var status = _enrollmentService.GetCourseEnrollmentStatus(studentId, courseId);
        return status ?? CourseEnrollmentStatus.Deleted;
    }
}