using LangSchool.Application.Services.DTOs.Pdf;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IPenaltyPointsReportService
{
    public PenaltyPointsDto GetPenaltyPointsReportData();
}