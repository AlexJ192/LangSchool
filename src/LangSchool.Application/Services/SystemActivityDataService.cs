using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Pdf;
using LangSchool.Application.Services.DTOs.Pdf;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class SystemActivityDataService
{
    private readonly ILanguageStatsService  _languageStatsService;
    private readonly IMonthlyCourseStatsService  _monthlyCourseStatsService;

    public SystemActivityDataService(ILanguageStatsService languageStatsService, IMonthlyCourseStatsService monthlyCourseStatsService)
    {
        _languageStatsService = languageStatsService;
        _monthlyCourseStatsService = monthlyCourseStatsService;
    }

    public SystemActivityReportDto GetSystemActivityReport()
    {
        var endDate = DateTime.Now;
        var startDate = endDate.AddYears(-1);
        var languageStats = _languageStatsService.GetLanguageStatistics(startDate, endDate);
        var monthlyStats = _monthlyCourseStatsService.GetMonthlyCourseStatistics(startDate, endDate);
        var mostPopularLanguage = _languageStatsService.GetMostPopularLanguage(startDate, endDate);
        return new SystemActivityReportDto {GenerationDate = DateTime.Now, PeriodStartDate = startDate, PeriodEndDate = endDate, LanguageStats = languageStats, MonthlyStats = monthlyStats, MostPopularLanguage = mostPopularLanguage };
    }
}