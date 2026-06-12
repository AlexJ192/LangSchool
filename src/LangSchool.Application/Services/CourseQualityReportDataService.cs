using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Pdf;
using LangSchool.Application.Services.DTOs.Pdf;

namespace LangSchool.Application.Services;

public class CourseQualityReportDataService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IStudentPerformanceRepository _studentPerformanceRepository;
    private readonly ITeacherRatingRepository _teacherRatingRepository;
    private readonly IWithdrawalRepository _withdrawalRepository;
    public CourseQualityReportDataService(ICourseRepository courseRepository, IStudentPerformanceRepository studentPerformanceRepository, ITeacherRatingRepository teacherRatingRepository, IWithdrawalRepository withdrawalRepository) {
        _courseRepository = courseRepository;
        _studentPerformanceRepository = studentPerformanceRepository;
        _teacherRatingRepository = teacherRatingRepository;
        _withdrawalRepository = withdrawalRepository;
    }
    public CourseQualityReportDto GetCourseQualityReportData() {
        var oneYearAgo = DateTime.Now.AddYears(-1); var allCourses = _courseRepository.GetAllCourses(); var finishedCourses = allCourses.Where(c => c.Status == CourseStatus.Finished && c.EndDate.ToDateTime(TimeOnly.MinValue) >= oneYearAgo).ToList(); var knowledgeGrades = new List<double>(); var activityGrades = new List<double>(); var teacherRatings = new List<double>(); var courseDetails = new List<CourseQualityDetailDto>(); int totalCompleted = 0; int totalDroppedOut = 0;
        foreach (var course in finishedCourses) {
            var performances = _studentPerformanceRepository.GetStudentPerformanceForCourse(course.Id);
            var ratings = _teacherRatingRepository.GetByTeacher(course.TeacherId);
            var withdrawals = _withdrawalRepository.GetByCourse(course.Id);
            var courseKnowledgeGrades = performances.Select(p => (double)p.Grade).ToList();
            var courseTeacherRatings = ratings.Select(r => (double)r.Rating).ToList();
            int courseCompleted = performances.Count(p => p.Grade >= 6);
            int courseDroppedOut = withdrawals.Count(w => w.Status == WithdrawalStatus.Approved);
            knowledgeGrades.AddRange(courseKnowledgeGrades);
            activityGrades.AddRange(courseKnowledgeGrades); teacherRatings.AddRange(courseTeacherRatings);
            totalCompleted += courseCompleted; totalDroppedOut += courseDroppedOut; courseDetails.Add(new CourseQualityDetailDto { CourseName = $"{course.Language} {course.LanguageLevel}", Language = course.Language, LanguageLevel = course.LanguageLevel.ToString(), AverageKnowledgeGrade = courseKnowledgeGrades.Any() ? courseKnowledgeGrades.Average() : 0, AverageActivityGrade = courseKnowledgeGrades.Any() ? courseKnowledgeGrades.Average() : 0, AverageTeacherRating = courseTeacherRatings.Any() ? courseTeacherRatings.Average() : 0, CompletedCount = courseCompleted, DroppedOutCount = courseDroppedOut }); }
        int totalStudents = totalCompleted + totalDroppedOut;
        return new CourseQualityReportDto { GenerationDate = DateTime.Now, AverageKnowledgeGrade = StatisticsHelper.CalculateAverage(knowledgeGrades), KnowledgeVariance = StatisticsHelper.CalculateVariance(knowledgeGrades), AverageActivityGrade = StatisticsHelper.CalculateAverage(activityGrades), ActivityVariance = StatisticsHelper.CalculateVariance(activityGrades), AverageTeacherRating = StatisticsHelper.CalculateAverage(teacherRatings), TeacherRatingVariance = StatisticsHelper.CalculateVariance(teacherRatings), CompletionRate = StatisticsHelper.CalculatePercentage(totalCompleted, totalStudents), DropoutRate = StatisticsHelper.CalculatePercentage(totalDroppedOut, totalStudents), CourseDetails = courseDetails };
    }
}
