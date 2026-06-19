namespace LangSchool.Application.Services.DTOs;

public class CoursesPenaltyPointsDto
{
    public long CourseId { get; set; }
    public string Language { get; set; } = string.Empty;
    public int TotalPenaltyPoints { get; set; }
    public float AverageGrade { get; set; }
}