namespace LangSchool.Application.Services.DTOs.Pdf;

public class CourseQualityReportDto
{
    public DateTime GenerationDate { get; set; } = DateTime.Now;
    public double AverageKnowledgeGrade { get; set; }
    public double KnowledgeVariance { get; set; }
    public double AverageActivityGrade { get; set; }
    public double ActivityVariance { get; set; }
    public double AverageTeacherRating { get; set; }
    public double TeacherRatingVariance { get; set; }
    public double CompletionRate { get; set; }
    public double DropoutRate { get; set; }
    public List<CourseQualityDetailDto> CourseDetails { get; set; } = new(); 
}