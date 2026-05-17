using LangSchool.Application.Database.Repositories;

namespace LangSchool.Application.Services;
using LangSchool.Application.Domain;
using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

public class EmailService
{
    public async Task SendEmailAsync(
        string fromEmail,
        string toEmail,
        string subject,
        string body)
    {
        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(
                "Lang School",
                fromEmail));

        message.To.Add(
            MailboxAddress.Parse(toEmail));

        message.Subject = subject;

        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var client = new SmtpClient();

        await client.ConnectAsync(
            "localhost",
            1025,
            false);

        await client.SendAsync(message);

        await client.DisconnectAsync(true);
    }

    public async void SendAceptedEnrollmentMessage(long teacherId, long studentId, long courseId)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Prihvacena prijava";
        string message = "Postovani,\n\nObavestavamo vas da je vasa prijava za kurs " 
                         + course.Language + " " + course.LanguageLevel.ToString()
                         + " odobrena.";
        await SendEmailAsync(
            teacherEmail,
            studentEmail,
            subject,
            message);
    }
    
    public async void SendDeclinedEnrollmentMessage(long teacherId, long studentId, long courseId, string reason)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Odbijena prijava";
        string message = "Postovani,\n\nObavestavamo vas da je vasa prijava za kurs " 
                         + course.Language + " " + course.LanguageLevel.ToString()
                         + " odbijena./n/nRazlog odbijanja: " + reason;
        await SendEmailAsync(
            teacherEmail,
            studentEmail,
            subject,
            message);
    }
    
    public async void SendPenalizedMessage(long teacherId, long studentId, long courseId, string reason)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Penalni poeni";
        string message = "Postovani,\n\nObavestavamo vas da Vas je profesor sa kursa " 
                         + course.Language + " " + course.LanguageLevel.ToString()
                         + "kaznio penalnim poenom./n/nKaznjeni ste zbog: " + reason;
        await SendEmailAsync(
            teacherEmail,
            studentEmail,
            subject,
            message);
    }
}