using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ILanguageStatsService
{
    List<LanguageStats> GetLanguageStatistics(DateTime startDate, DateTime endDate);
    LanguageStats? GetMostPopularLanguage(DateTime startDate, DateTime endDate);
    List<Course> GetCoursesInPeriod(DateTime startDate, DateTime endDate);
}