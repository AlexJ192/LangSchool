using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseBaseViewModel : BaseViewModel
{
    protected readonly ICourseService _courseService;
    protected readonly ICourseQueryService _queryService;
    protected readonly ITeacherService _teacherService;
    protected readonly StudentService _studentService;
    protected readonly ICourseEnrollmentService _enrollmentService;
    protected readonly EmailService _emailService;
    protected readonly long _userId;
    protected readonly ICourseEnrollmentService _courseEnrollmentService;
    protected readonly ICourseClosureService _courseClosureService;

    protected CourseBaseViewModel(ICourseService courseService, ITeacherService teacherService, StudentService studentService, ICourseEnrollmentService enrollmentService, EmailService emailService, long userId,ICourseQueryService? queryService = null, ICourseEnrollmentService? courseEnrollmentService = null,ICourseClosureService? courseClosureService=null)
    {
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _userId = userId;
        _queryService = queryService ?? Injector.CreateInstance<ICourseQueryService>();
        _courseEnrollmentService = courseEnrollmentService ?? Injector.CreateInstance<ICourseEnrollmentService>(); 
        //_courseClosureService = courseClosureService ?? Injector.CreateInstance<ICourseClosureService>();
        _courseClosureService = courseClosureService ?? new CourseClosureService(new CourseCsvRepository());
    }
    public ICourseService GetCourseService() => _courseService;
    public ITeacherService GetTeacherService() => _teacherService;
    public StudentService GetStudentService() => _studentService;
    public ICourseEnrollmentService GetEnrollmentService() => _enrollmentService;
    public EmailService GetEmailService() => _emailService;
    public ICourseQueryService GetCourseQueryService() => _queryService;
    public ICourseEnrollmentService GetCourseEnrollmentService() => _courseEnrollmentService;
    public ICourseClosureService GetCourseClosureService() => _courseClosureService;
    public long GetUserId() => _userId;
    public CourseDisplayDto? GetCourseById(long id) => _queryService.GetCourseById(id);
}