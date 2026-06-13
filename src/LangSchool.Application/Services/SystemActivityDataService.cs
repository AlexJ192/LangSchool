using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Pdf;
using LangSchool.Application.Services.DTOs.Pdf;

namespace LangSchool.Application.Services;

public class SystemActivityDataService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseEnrollmentQueryRepository _courseEnrollmentQueryRepository;
    private readonly IExamEnrollmentRepository _examEnrollmentRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly IStudentRepository _studentRepository;

    public SystemActivityDataService(ICourseRepository courseRepository, ICourseEnrollmentQueryRepository courseEnrollmentQueryRepository, IExamSessionDbRepository examSessionRepository, IExamEnrollmentRepository examEnrollmentRepository, IStudentRepository studentRepository)
    {
        _courseRepository = courseRepository;
        _courseEnrollmentQueryRepository = courseEnrollmentQueryRepository;
        _examSessionRepository = examSessionRepository;
        _examEnrollmentRepository = examEnrollmentRepository;
        _studentRepository = studentRepository;
    }

     public List<LanguageStats> GetLanguageStatistics(DateTime startDate, DateTime endDate)
    {
        var allCourses = _courseRepository.GetAllCourses();
        var coursesInPeriod = allCourses.Where(c => c.StartDate.ToDateTime(TimeOnly.MinValue) >= startDate && c.StartDate.ToDateTime(TimeOnly.MinValue) <= endDate).ToList();

        var allExams = _examSessionRepository.GetAllSessions();
        var examsInPeriod = allExams.Where(e => e.ExamDateTime >= startDate && e.ExamDateTime <= endDate).ToList();

        var allStudents = _studentRepository.GetAll();
        var languages = coursesInPeriod.Select(c => c.Language).Distinct().ToList();
        var result = new List<LanguageStats>();

        foreach (var language in languages)
        {
            var courses = coursesInPeriod.Where(c => c.Language == language).ToList();
            var exams = examsInPeriod.Where(e => e.Language == language).ToList();

            var uniqueStudents = new HashSet<long>();
            foreach (var course in courses)
            {
                var studentIds = _courseEnrollmentQueryRepository.GetCourseEnrollmentIds(course.Id);
                if (studentIds != null && studentIds.Any())
                {
                    foreach (var studentId in studentIds)
                    {
                        uniqueStudents.Add(studentId);
                    }
                }
            }

            var studentsInLanguage = allStudents.Where(s => uniqueStudents.Contains(s.Id)).ToList();
            double avgPenaltyPoints = studentsInLanguage.Any() ? studentsInLanguage.Average(s => s.PenaltyPoints) : 0;
            
            double avgEarnedPoints = 0;
            var examEnrollments = new List<ExamEnrollment>();
            foreach (var exam in exams)
            {
                var enrollments = _examEnrollmentRepository.GetExamEnrollments(exam.Id);
                examEnrollments.AddRange(enrollments);
            }

            if (examEnrollments.Any())
            {
                var validEnrollments = examEnrollments.Where(e => e.TotalPoints.HasValue).ToList();
                if (validEnrollments.Any()) {
                    avgEarnedPoints = validEnrollments.Average(e => e.TotalPoints ?? 0);
                }            
            }

            result.Add(new LanguageStats { Language = language, CourseCount = courses.Count, ExamCount = exams.Count, AveragePenaltyPoints = avgPenaltyPoints, AverageEarnedPoints = avgEarnedPoints, UniqueStudentsCount = uniqueStudents.Count });
        }

        return result.OrderBy(r => r.Language).ToList();
    }

    private List<MonthlyCourseStats> GetMonthlyCourseStatistics(DateTime startDate, DateTime endDate)
    {
        var allCourses = _courseRepository.GetAllCourses();
        var coursesInPeriod = allCourses.Where(c => c.StartDate.ToDateTime(TimeOnly.MinValue) >= startDate && c.StartDate.ToDateTime(TimeOnly.MinValue) <= endDate).ToList();
        var result = new List<MonthlyCourseStats>();
        
        var currentDate = startDate;
        while (currentDate <= endDate) {
            var monthName = currentDate.ToString("MMM yyyy");
            var coursesInMonth = coursesInPeriod.Count(c => c.StartDate.Year == currentDate.Year && c.StartDate.Month == currentDate.Month);
            
            result.Add(new MonthlyCourseStats { Month = monthName, CourseCount = coursesInMonth });
            currentDate = currentDate.AddMonths(1);
        }
        
        return result;
    }

    private LanguageStats? GetMostPopularLanguage(DateTime startDate, DateTime endDate)
    {
        var languageStats = GetLanguageStatistics(startDate, endDate);
        return languageStats.OrderByDescending(l => l.UniqueStudentsCount).FirstOrDefault();
    }

    public SystemActivityReportDto GetSystemActivityReport()
    {
        var endDate = DateTime.Now;
        var startDate = endDate.AddYears(-1);
        var languageStats = GetLanguageStatistics(startDate, endDate);
        var monthlyStats = GetMonthlyCourseStatistics(startDate, endDate);
        var mostPopularLanguage = GetMostPopularLanguage(startDate, endDate);
        return new SystemActivityReportDto {GenerationDate = DateTime.Now, PeriodStartDate = startDate, PeriodEndDate = endDate, LanguageStats = languageStats, MonthlyStats = monthlyStats, MostPopularLanguage = mostPopularLanguage };
       
    }
}