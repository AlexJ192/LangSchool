using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService
{
    private readonly ICourseEnrollmentRepository _courseEnrollmentRepository;
    private readonly EmailService _emailService;

    public CourseEnrollmentService(
        ICourseEnrollmentRepository? enrollmentRepository = null,
        EmailService? emailService = null)
    {
        _courseEnrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _emailService = emailService ?? new EmailService();
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId)
    {
        List<Student?> students = _courseEnrollmentRepository.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId)
    {
        List<Course?> courses = _courseEnrollmentRepository.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }

    public void RejectStudentEnrollment(long studentId)
    {
        _courseEnrollmentRepository.RejectStudentCourseEnrollment(studentId);
    }
    
    public void AcceptStudentEnrollment(long studentId)
    {
        _courseEnrollmentRepository.AcceptStudentCourseEnrollment(studentId);
    }
    
    public void AutoAcceptPendingEnrollments()
    {
        List<Domain.CourseEnrollment> emailParams = _courseEnrollmentRepository.AutoAcceptPendingEnrollments();
        foreach (var param in emailParams)
        {
            _emailService.SendAutomaticEnrollmentMessage(param.StudentId, param.CourseId);
        }
    }
}