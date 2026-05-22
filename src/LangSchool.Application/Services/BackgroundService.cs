using LangSchool.Application.Database.Repositories;

namespace LangSchool.Application.Services;

public class BackgroundService
{
    private readonly IConfigRepository _configRepository;
    private readonly EmailService _emailService;

    public BackgroundService(
        EmailService? emailService = null,
        IConfigRepository? configRepository = null,
        CourseService? courseService = null
        )
    {
        _emailService = emailService ?? new EmailService();
        _configRepository = configRepository ?? new ConfigDbRepository();

        AutoAcceptPendingEnrollments();
        AutoUpdateCourseStatus();
    }
    
    private void AutoAcceptPendingEnrollments()
    {
        List<Domain.CourseEnrollment> emailParams = _configRepository.AutoAcceptPendingEnrollments();
        foreach (var param in emailParams)
        {
            _emailService.SendAutomaticEnrollmentMessage(param.StudentId, param.CourseId);
        }
    }

    public void AutoUpdateCourseStatus()
    {
        _configRepository.UpdateStatusAutomatically();
    }
}