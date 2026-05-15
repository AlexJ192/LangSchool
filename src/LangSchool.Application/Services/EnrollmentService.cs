using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class EnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;

    public EnrollmentService(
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

    public List<Student> GetExamEnrolledStudents(long examId)
    {
        List<Student?> students = _enrollmentRepository.GetExamEnrollmentStudents(examId);
        students.RemoveAll(student => student == null);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId)
    {
        List<Course?> courses = _enrollmentRepository.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }
}