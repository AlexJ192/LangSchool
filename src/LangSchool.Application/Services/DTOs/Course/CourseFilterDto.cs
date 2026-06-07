using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Course;

public class CourseFilterDto
{
    public string? Language { get; set; }
    public LanguageLevel? LanguageLevel { get; set; }
    public DateOnly? StartDateFrom { get; set; }
    public DateOnly? StartDateTo { get; set; }
    public int? DurationInWeeks { get; set; }
    public bool? IsOnline { get; set; }
    public CourseStatus? Status { get; set; }
    public long? TeacherId { get; set; }
    
    public bool HasAnyFilter => Language != null || LanguageLevel.HasValue || StartDateFrom.HasValue || StartDateTo.HasValue || DurationInWeeks.HasValue || IsOnline.HasValue || Status.HasValue || TeacherId.HasValue;
}