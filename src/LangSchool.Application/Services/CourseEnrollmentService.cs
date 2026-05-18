using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly EmailService _emailService;

    public CourseEnrollmentService(
        IEnrollmentRepository? enrollmentRepository = null,
        EmailService? emailService = null)
    {
        _enrollmentRepository = enrollmentRepository ?? new EnrollmentDbRepository();
        _emailService = emailService ?? new EmailService();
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
    
    public void AutoAcceptPendingEnrollments()
    {
        List<CourseEnrollment> emailParams = _enrollmentRepository.AutoAcceptPendingEnrollments();
        foreach (var param in emailParams)
        {
            _emailService.SendAutomaticEnrollmentMessage(param.StudentId, param.CourseId);
        }
    }
}