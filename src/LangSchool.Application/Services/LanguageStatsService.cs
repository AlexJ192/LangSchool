using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class LanguageStatsService : ILanguageStatsService
{
    private readonly ICourseRepository _courseRepository; 
    private readonly ICourseEnrollmentQueryRepository _courseEnrollmentQueryRepository;
    private readonly IExamEnrollmentRepository _examEnrollmentRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly IStudentRepository _studentRepository;

    public LanguageStatsService(ICourseRepository courseRepository,ICourseEnrollmentQueryRepository courseEnrollmentQueryRepository, IExamEnrollmentRepository examEnrollmentRepository, IExamSessionDbRepository examSessionRepository, IStudentRepository studentRepository)
    {
        _courseRepository = courseRepository;
        _courseEnrollmentQueryRepository = courseEnrollmentQueryRepository;
        _examEnrollmentRepository = examEnrollmentRepository;
        _examSessionRepository = examSessionRepository;
        _studentRepository = studentRepository;
    }
    
    public List<LanguageStats> GetLanguageStatistics(DateTime startDate, DateTime endDate) {
        var coursesInPeriod = GetCoursesInPeriod(startDate, endDate);
        var examsInPeriod = GetCExamsInPeriod(startDate, endDate);
        var languages = coursesInPeriod.Select(c => c.Language).Distinct().ToList();
        
        var result = new List<LanguageStats>();
        foreach (var language in languages)
        {
            var stats = CalculateLanguageStats(language, coursesInPeriod, examsInPeriod);
            result.Add(stats);
        }

        return result.OrderBy(r => r.Language).ToList(); 
    }
    
    public List<Course> GetCoursesInPeriod(DateTime startDate, DateTime endDate)
    {
        return _courseRepository.GetAllCourses().Where(c => c.StartDate.ToDateTime(TimeOnly.MinValue) >= startDate && c.StartDate.ToDateTime(TimeOnly.MinValue) <= endDate).ToList();

    }
    
    public LanguageStats? GetMostPopularLanguage(DateTime startDate, DateTime endDate)
    {
        var languageStats = GetLanguageStatistics(startDate, endDate);
        return languageStats.OrderByDescending(l => l.UniqueStudentsCount).FirstOrDefault();
    }
    
    private List<ExamSession> GetCExamsInPeriod(DateTime startDate, DateTime endDate)
    {
        return _examSessionRepository.GetAllSessions().Where(e => e.ExamDateTime >= startDate && e.ExamDateTime <= endDate).ToList();
    }
    
    private LanguageStats CalculateLanguageStats(string language, List<Course> coursesInPeriod, List<ExamSession> examsInPeriod)
    {
        var courses = coursesInPeriod.Where(c => c.Language == language).ToList();
        var exams = examsInPeriod.Where(e => e.Language == language).ToList();
        
        var uniqueStudents = GetUniqueStudentsForCourses(courses);
        double avgPenaltyPoints = CalculateAveragePenaltyPoints(uniqueStudents);
        double avgEarnedPoints = CalculateAverageEarnedPoints(exams);

        return new LanguageStats { Language = language, CourseCount = courses.Count, ExamCount = exams.Count, AveragePenaltyPoints = avgPenaltyPoints, AverageEarnedPoints = avgEarnedPoints, UniqueStudentsCount = uniqueStudents.Count };
    }
    
    private HashSet<long> GetUniqueStudentsForCourses(List<Course> courses)
    {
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

        return uniqueStudents;
    }

    private double CalculateAveragePenaltyPoints(HashSet<long> studentIds)
    {
        var allStudents = _studentRepository.GetAll();
        var studentsInLanguage = allStudents.Where(s => studentIds.Contains(s.Id)).ToList();
        return studentsInLanguage.Any() ? studentsInLanguage.Average(s => s.PenaltyPoints) : 0;
    }
    
    private double CalculateAverageEarnedPoints(List<ExamSession> exams)
    {
        var examEnrollments = new List<ExamEnrollment>();
        foreach (var exam in exams)
        {
            var enrollments = _examEnrollmentRepository.GetExamEnrollments(exam.Id);
            examEnrollments.AddRange(enrollments);
        }
        if (!examEnrollments.Any()) return 0;
        var validEnrollments = examEnrollments.Where(e => e.HasFinished()).ToList();
        return validEnrollments.Any() ? validEnrollments.Average(e => e.Grade?.TotalPoints ?? 0) : 0;
    }
}
