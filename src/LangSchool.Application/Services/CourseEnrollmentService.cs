using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using CourseEnrollment = LangSchool.Application.Domain.CourseEnrollment;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService
{
    private readonly ICourseEnrollmentRepository _enrollmentRepository;

    public CourseEnrollmentService(
        ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId)
    {
        List<Student?> students = _enrollmentRepository.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null && student.IsDeleted == false);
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

    public CourseEnrollmentStatus GetEnrollmentStatus(long studentId, long courseId)
    {
        var status = _enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        return status ?? CourseEnrollmentStatus.Deleted;
    }
    
    public CourseEnrollment? GetEnrollment(long studentId, long courseId)
    {
        var courseEnrollment = _enrollmentRepository.GetCourseEnrollmentForStudent(studentId, courseId);
        return (courseEnrollment.Status == CourseEnrollmentStatus.Deleted ||
                courseEnrollment.Status == CourseEnrollmentStatus.Withdrawn)
                ?null:courseEnrollment;
    }

    public void GradeStudent(long studentId, long courseId, int grade)
    {
        _enrollmentRepository.GradeStudent(studentId, courseId, grade);
    }
}