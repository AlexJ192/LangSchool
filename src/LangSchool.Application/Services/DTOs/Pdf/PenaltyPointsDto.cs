namespace LangSchool.Application.Services.DTOs.Pdf;

public class PenaltyPointsDto
{
    public List<GroupedPenaltyPointsDto> GroupedPenaltyPoints { get; set; }
    public double GroupedCorrelation { get; set; }
    public List<CoursesPenaltyPointsDto> PenaltyPointsData { get; set; }
    public double CourseCorrelation { get; set; }
}