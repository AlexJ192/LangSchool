using System.Net.Mail;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class TopStudentsNotificationService
{
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;

    public TopStudentsNotificationService(ICourseEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
    }
    public List<Course> GetFinishedCourses()
    {
        return _enrollmentRepository.GetFinishedCourses();
    }
    public List<StudentPerformance> GetTopStudents(long courseId, bool prioritizeKnowledge, int topCount = 3)
    {
        var performances = _enrollmentRepository.GetStudentPerformanceForCourse(courseId);
        foreach (var student in performances)
        {
            if (prioritizeKnowledge)
            {
                student.Score = (student.Grade * 0.7) - (student.PenaltyPoints * 0.3);
            }
            else
            {
                student.Score = (student.Grade * 0.3) - (student.PenaltyPoints * 0.7);
            }
        }
        return performances.OrderByDescending(performance => performance.Score).Take(topCount).ToList();
    }
    public async Task<bool> SendCongratulatoryEmailToTopStudents(long courseId, bool prioritizeKnowledge, Action<string, bool> onStatusMessage)
    {
        try
        {
            var course = _courseRepository.GetById(courseId);
            if (course == null)
            {
                onStatusMessage("Kurs nije pronađen.", true);
                return false;
            }
            var topStudents = GetTopStudents(courseId, prioritizeKnowledge);
            if (topStudents.Count == 0)
            {
                onStatusMessage("Nema studenata koji su završili ovaj kurs.", true);
                return false;
            }
            int emailsSent = 0;
            foreach (var student in topStudents)
            {
                if (await SendEmail(student, course))
                {
                    emailsSent++;
                }
            }
            onStatusMessage($"Uspešno poslato {emailsSent} od {topStudents.Count} zahvalnica.", false);
            return true;
        }
        catch (Exception ex)
        {
            onStatusMessage($"Greška: {ex.Message}", true);
            return false;
        }
    }
    private async Task<bool> SendEmail(StudentPerformance student, Course course)
    {
        try
        {
            using var client = new SmtpClient("localhost", 25); 
            client.EnableSsl = false;
            var subject = $"Čestitamo!Jedan od najboljih studenata ste na kursu {course.Language} {course.LanguageLevel}";
            var body = 
                $@"Poštovani/a {student.StudentName},
                Ovim putem bismo želeli da Vam čestitamo na izuzetnom uspehu, jer ste jedan od najboljih studenata na kursu {course.Language} {course.LanguageLevel} sa ostvarenih {student.Score:F2}/7 poena.

                Ocena: {student.Grade}/10
                Penalni poeni: {student.PenaltyPoints}

                Vaš trud i zalaganje su primećeni. 
                Nastavite sa istim entuzijazmom!
                Nadamo se da ćete nastaviti da pohađate kurseve u Langschool školi!

                Srdačan pozdrav,
                LangSchool tim
                ";
            var mailMessage = new MailMessage("noreply@langschool.com", student.StudentEmail, subject, body);
            await client.SendMailAsync(mailMessage);
            return true;
        }
        catch
        {
            return false;
        }
    }
}