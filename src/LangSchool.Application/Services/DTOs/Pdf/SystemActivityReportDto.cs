using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Pdf;

public class SystemActivityReportDto
{
    public DateTime GenerationDate { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public List<LanguageStats> LanguageStats { get; set; } = new();
    public List<MonthlyCourseStats> MonthlyStats { get; set; } = new();
    public LanguageStats MostPopularLanguage { get; set; } = new();
}