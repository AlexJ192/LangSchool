using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseRecommendationService
{
    private readonly ICourseRepository _courseRepository;
    private readonly LanguageLevel[] _allLevels = { LanguageLevel.A1, LanguageLevel.A2, LanguageLevel.B1, LanguageLevel.B2, LanguageLevel.C1, LanguageLevel.C2 };
    public CourseRecommendationService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }
    public List<CourseRecommendation> GetRecommendationsForCompletedCourse(Course completedCourse)
    {
        var recommendations = new List<CourseRecommendation>();
        var allAvailableCourses = GetAllAvailableCourses();
        var nextLevel = GetNextLevel(completedCourse.LanguageLevel);
        if (nextLevel.HasValue)
        {
            var nextLevelCourse = allAvailableCourses.FirstOrDefault(course => course.Language.Equals(completedCourse.Language, StringComparison.OrdinalIgnoreCase) && course.LanguageLevel == nextLevel.Value);
            if (nextLevelCourse != null)
            {
                recommendations.Add(new CourseRecommendation(nextLevelCourse, 
                    $"Nastavite sa {completedCourse.Language} {GetLevelDisplay(nextLevel.Value)} kursom."));
            }
        }
        var sameLevelCourses = allAvailableCourses.Where(course => course.LanguageLevel == completedCourse.LanguageLevel && !course.Language.Equals(completedCourse.Language, StringComparison.OrdinalIgnoreCase)).Take(3).ToList();
        foreach (var course in sameLevelCourses)
        {
            recommendations.Add(new CourseRecommendation(course, 
                $"Probajte {course.Language} {GetLevelDisplay(course.LanguageLevel)}."));
        }
        return recommendations;
    }
    private List<Course> GetAllAvailableCourses()
    {
        var allCourses = _courseRepository.GetAllCourses();
        var futureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        return allCourses.Where(course => course.Status == CourseStatus.Scheduled && course.StartDate >= futureDate && (course.MaxStudents == null || _courseRepository.GetEnrollmentCount(course.Id) < course.MaxStudents)).ToList();
    }
    private LanguageLevel? GetNextLevel(LanguageLevel currentLevel)
    {
        for (int i = 0; i < _allLevels.Length - 1; i++)
        {
            if (_allLevels[i] == currentLevel)
                return _allLevels[i + 1];
        }
        return null;
    }
    private string GetLevelDisplay(LanguageLevel level)
    {
        return level switch
        {
            LanguageLevel.A1 => "A1",
            LanguageLevel.A2 => "A2",
            LanguageLevel.B1 => "B1",
            LanguageLevel.B2 => "B2",
            LanguageLevel.C1 => "C1",
            LanguageLevel.C2 => "C2",
            _ => level.ToString()
        };
    }
}