using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Course;

public class CourseValidationDto
{
    public string Language { get; set; } = string.Empty;
    public int DurationInWeeks { get; set; }
    public ClassDays ClassDays { get; set; }
    public DateOnly StartDate { get; set; }
    public bool IsOnline { get; set; }
    public int? MaxStudents { get; set; }
}