using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class MonthlyCourseStatsService : IMonthlyCourseStatsService
{
    private readonly ILanguageStatsService _languageStatsService;
    
    public MonthlyCourseStatsService(ILanguageStatsService languageStatsService)
    {
        _languageStatsService = languageStatsService;
    }
    
    public List<MonthlyCourseStats> GetMonthlyCourseStatistics(DateTime startDate, DateTime endDate)
    {
        var coursesInPeriod = _languageStatsService.GetCoursesInPeriod(startDate, endDate);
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
    
    
}