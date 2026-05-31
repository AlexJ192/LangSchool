using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseBaseViewModel : BaseViewModel
{
    protected readonly ICourseService _courseService;
    protected readonly ITeacherService _teacherService;
    protected readonly StudentService _studentService;
    protected readonly CourseEnrollmentService _enrollmentService;
    protected readonly EmailService _emailService;
    protected readonly long _userId;

    protected CourseBaseViewModel(ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, long userId)
    {
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _userId = userId;
    }
    public ICourseService GetCourseService() => _courseService;
    public ITeacherService GetTeacherService() => _teacherService;
    public StudentService GetStudentService() => _studentService;
    public CourseEnrollmentService GetEnrollmentService() => _enrollmentService;
    public EmailService GetEmailService() => _emailService;
    public long GetUserId() => _userId;
    public CourseDisplayDto? GetCourseById(long id) => _courseService.GetCourseById(id);
}