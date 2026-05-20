using LangSchool.Application.Database.Repositories;

namespace LangSchool.Application.Services;

public class BackgroundService
{
    private readonly IConfigRepository _configRepository;
    private readonly EmailService _emailService;
    private readonly CourseService _courseService;

    public BackgroundService(
        EmailService? emailService = null,
        IConfigRepository? configRepository = null,
        CourseService? courseService = null
        )
    {
        _emailService = emailService ?? new EmailService();
        _configRepository = configRepository ?? new ConfigDbRepository();
        _courseService = courseService ?? new CourseService();

        AutoAcceptPendingEnrollments();
    }
    
    private void AutoAcceptPendingEnrollments()
    {
        List<Domain.CourseEnrollment> emailParams = _configRepository.AutoAcceptPendingEnrollments();
        foreach (var param in emailParams)
        {
            _emailService.SendAutomaticEnrollmentMessage(param.StudentId, param.CourseId);
        }
    }

    private void AutoUpdateCourseStatus()
    {
        _courseService.UpdateStatusAutomatically();
    }
}