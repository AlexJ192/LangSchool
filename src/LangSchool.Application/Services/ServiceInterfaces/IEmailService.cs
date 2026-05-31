namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IEmailService
{
    Task SendEmailAsync(string fromEmail, string toEmail, string subject, string body);
    Task SendAcceptedEnrollmentMessage(long teacherId, long studentId, long courseId);
    Task SendDeclinedEnrollmentMessage(long teacherId, long studentId, long courseId, string reason);
    Task SendPenalizedMessage(long teacherId, long studentId, long courseId, string reason);
    Task SendAutomaticEnrollmentMessage(long studentId, long courseId);
}