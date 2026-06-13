using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IMonthlyCourseStatsService
{
    List<MonthlyCourseStats> GetMonthlyCourseStatistics(DateTime startDate, DateTime endDate);
}