using LangSchool.Application.Database.Repositories;
using MailKit.Net.Smtp;
using MimeKit;

namespace LangSchool.Application.Services;

public class EmailService
{
    private const string SmtpHost = "localhost";
    private const int SmtpPort = 25;
    public async Task SendEmailAsync(string fromEmail, string toEmail, string subject, string body)
    {
        var message = new MimeMessage(); message.From.Add(new MailboxAddress("Lang School", fromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };
        using var client = new SmtpClient();
        await client.ConnectAsync(SmtpHost, SmtpPort, false);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
    public async Task SendAcceptedEnrollmentMessage(long teacherId, long studentId, long courseId)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Prihvacena prijava";
        string message =
            "Postovani,\n\n" +
            "Obavestavamo vas da je vasa prijava za kurs " +
            course.Language + " " +
            course.LanguageLevel +
            " odobrena.";
        await SendEmailAsync(teacherEmail, studentEmail, subject, message);
    }

    public async Task SendDeclinedEnrollmentMessage(long teacherId, long studentId, long courseId, string reason)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Odbijena prijava";
        string message =
            "Postovani,\n\n" +
            "Obavestavamo vas da je vasa prijava za kurs " +
            course.Language + " " +
            course.LanguageLevel +
            " odbijena.\n\n" +
            "Razlog odbijanja: " + reason;
        await SendEmailAsync(teacherEmail, studentEmail, subject, message);
    }
    public async Task SendPenalizedMessage(long teacherId, long studentId, long courseId, string reason)
    {
        var teacherEmail = (new TeacherDbRepository()).GetById(teacherId).EmailAddress;
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Penalni poeni";
        string message =
            "Postovani,\n\n" +
            "Obavestavamo vas da Vas je profesor sa kursa " +
            course.Language + " " +
            course.LanguageLevel +
            " kaznio penalnim poenom.\n\n" +
            "Kaznjeni ste zbog: " + reason;
        await SendEmailAsync(teacherEmail, studentEmail, subject, message);
    }

    public async Task SendAutomaticEnrollmentMessage(long studentId, long courseId)
    {
        var senderEmail = "lang_school@example.com";
        var studentEmail = (new StudentDbRepository()).GetById(studentId).EmailAddress;
        var course = (new CourseDbRepository()).GetById(courseId);
        string subject = "Prihvacena prijava";
        string message =
            "Postovani,\n\n" +
            "Obavestavamo vas da je vasa prijava za kurs " +
            course.Language + " " +
            course.LanguageLevel +
            " odobrena.";
        await SendEmailAsync(senderEmail, studentEmail, subject, message);
    }
    public async Task SendReportEmail(string toEmail, byte[] pdfBytes, string fileName, string purpose)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Lang School", "noreply@langschool.com"));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = $"LangSchool - {fileName.Replace(".pdf", "")}";
        var body = new TextPart("plain") { Text = $"Poštovani,\n\nU prilogu se nalazi traženi izveštaj o {purpose}.\n\nSrdačan pozdrav,\nLang School" };
        var attachment = new MimePart("application/pdf")
        {
            Content = new MimeContent(new MemoryStream(pdfBytes)),
            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
            ContentTransferEncoding = ContentEncoding.Base64,
            FileName = fileName
        };
        var multipart = new Multipart("mixed");
        multipart.Add(body);
        multipart.Add(attachment);
        message.Body = multipart;
        using var client = new SmtpClient();
        await client.ConnectAsync(SmtpHost, SmtpPort, false);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
