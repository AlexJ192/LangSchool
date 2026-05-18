namespace LangSchool.Application.Services;

public class EnrollmentBackgroundService
{
    private readonly CourseEnrollmentService _courseEnrollmentService;
    private readonly Timer _timer;

    public EnrollmentBackgroundService()
    {
        _courseEnrollmentService = new CourseEnrollmentService();

        _timer = new Timer(
            ExecuteTask,
            null,
            TimeSpan.Zero,
            TimeSpan.FromHours(24));
    }

    private void ExecuteTask(object? state)
    {
        _courseEnrollmentService.AutoAcceptPendingEnrollments();
    }
}