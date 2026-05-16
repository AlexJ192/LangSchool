using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;

    public CourseEnrollmentService(
        IEnrollmentRepository? enrollmentRepository = null)
    {
        _enrollmentRepository = enrollmentRepository ?? new EnrollmentDbRepository();
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId)
    {
        List<Student?> students = _enrollmentRepository.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId)
    {
        List<Course?> courses = _enrollmentRepository.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }

    public void RejectStudentEnrollment(long studentId)
    {
        _enrollmentRepository.RejectStudentCourseEnrollment(studentId);
    }
    
    public void AcceptStudentEnrollment(long studentId)
    {
        _enrollmentRepository.AcceptStudentCourseEnrollment(studentId);
    }
}