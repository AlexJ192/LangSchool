namespace LangSchool.Application.Services.DTOs;

public class GroupedPenaltyPointsDto
{
    public int PenaltyPoints { get; set; }
    public float AverageGrade { get; set; }
    public int StudentCount { get; set; }
    public int GradedEnrollments { get; set; }
}