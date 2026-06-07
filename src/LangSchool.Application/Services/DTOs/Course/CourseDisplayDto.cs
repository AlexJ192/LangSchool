using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Course;

public class CourseDisplayDto
{
    public long Id { get; set; }
    public long TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;  
    public string Language { get; set; } = string.Empty;
    public LanguageLevel LanguageLevel { get; set; }
    public int DurationInWeeks { get; set; }
    public ClassDays ClassDays { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsOnline { get; set; }
    public int? MaxStudents { get; set; }
    public CourseStatus Status { get; set; }
    public bool CreatedByDirector { get; set; }
    public int ClassDaysValue => (int)ClassDays;
    public bool CanBeUpdated { get; set; }
    public int CurrentEnrollments { get; set; }
    public int AvailableSpots => MaxStudents.HasValue ? MaxStudents.Value - CurrentEnrollments : int.MaxValue;
    
    
}