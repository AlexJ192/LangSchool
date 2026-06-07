using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Course;

public class CourseInputDto
{
    public long TeacherId { get; set; }
    public string Language { get; set; }=string.Empty;
    public LanguageLevel LanguageLevel { get; set; }
    public int DurationInWeeks { get; set; }
    public ClassDays ClassDays { get; set; }
    public DateOnly StartDate { get; set; }
    public bool IsOnline { get; set; }
    public int? MaxStudents { get; set; }
    
    public bool CreatedByDirector { get; set; }
    public long? Id { get; set; }
    
    
}