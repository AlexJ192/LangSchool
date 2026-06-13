namespace LangSchool.Application.Services.DTOs.Pdf;

public class CourseQualityDetailDto
{
    public string CourseName { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string LanguageLevel { get; set; } = string.Empty;
    public double AverageKnowledgeGrade { get; set; }
    public double AverageActivityGrade { get; set; }
    public double AverageTeacherRating { get; set; }
    public int CompletedCount { get; set; }
    public int DroppedOutCount { get; set; }
}