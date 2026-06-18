using System.Net.Mail;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionNotificationService
{
    private readonly ExamSessionService _examSessionService;
    private readonly IExamEnrollmentRepository _examEnrollmentRepository;

    public ExamSessionNotificationService(
        ExamSessionService examSessionService,
        IExamEnrollmentRepository examEnrollmentRepository)
    {
        _examSessionService = examSessionService;
        _examEnrollmentRepository = examEnrollmentRepository;
    }

    public List<ExamSession> GetAllSessions()
    {
        return _examSessionService.GetAll().OrderByDescending(session => session.ExamDateTime).ToList();
    }

    public async Task<bool> SendNotificationToExamStudents(long examId, Action<string, bool> onStatusMessage)
    {
        try
        {
            ExamSession? session = _examSessionService.GetAll().FirstOrDefault(s => s.Id == examId);
            if (session is null)
            {
                onStatusMessage("Ispitni termin nije pronađen.", true);
                return false;
            }

            if (!session.IsGraded())
            {
                onStatusMessage("Obaveštenja se mogu slati samo za ocenjene ispitne termine.", true);
                return false;
            }

            List<ExamEnrollment> enrollments = _examEnrollmentRepository.GetExamEnrollments(examId);
            List<Student> students = _examEnrollmentRepository.GetStudentsEnrolledInExam(examId);
            if (students.Count == 0)
            {
                onStatusMessage("Nema prijavljenih studenata za ovaj ispit.", true);
                return false;
            }

            Dictionary<long, ExamEnrollment> enrollmentByStudentId = enrollments.ToDictionary(enrollment => enrollment.StudentId);

            int emailsSent = 0;
            foreach (Student student in students)
            {
                if (!enrollmentByStudentId.TryGetValue(student.Id, out ExamEnrollment? enrollment))
                {
                    continue;
                }

                if (await SendEmail(student, session, enrollment))
                {
                    emailsSent++;
                }
            }

            onStatusMessage($"Uspešno poslato {emailsSent} od {students.Count} obaveštenja.", false);
            return true;
        }
        catch (Exception ex)
        {
            onStatusMessage($"Greška: {ex.Message}", true);
            return false;
        }
    }

    private static async Task<bool> SendEmail(Student student, ExamSession session, ExamEnrollment enrollment)
    {
        try
        {
            using var client = new SmtpClient("localhost", 25);
            client.EnableSsl = false;

            string subject = $"Obaveštenje o rezultatu ispita - {session.Language} {session.LanguageLevel}";
            string passFail = enrollment.Status switch
            {
                ExamEnrollmentStatus.Passed => "Položio/la ste ispit.",
                ExamEnrollmentStatus.Failed => "Niste položili ispit.",
                _ => "Rezultat ispita još nije konačno obrađen."
            };

            string body =
                $@"Poštovani/a {student.Name},

{passFail}

Detaljni bodovi:
- Čitanje: {FormatPoints(enrollment.Grade.ReadingExamPoints)}
- Pisanje: {FormatPoints(enrollment.Grade.WritingExamPoints)}
- Slušanje: {FormatPoints(enrollment.Grade.ListeningExamPoints)}
- Usmeni: {FormatPoints(enrollment.Grade.OralExamPoints)}

Ispit: {session.Language} ({session.LanguageLevel})
Datum održavanja: {session.ExamDateTime:dd.MM.yyyy HH:mm}

Srdačan pozdrav,
LangSchool tim";

            var mailMessage = new MailMessage("noreply@langschool.com", student.EmailAddress, subject, body);
            await client.SendMailAsync(mailMessage);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string FormatPoints(int? points)
    {
        return points.HasValue ? points.Value.ToString() : "nije uneto";
    }
}
