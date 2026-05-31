using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Course;

public class DateRangeDto
{
    public long TeacherId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ClassDays Days { get; set; }
    public long ExcludeCourseId { get; set; }
    
    public static DateRangeDto Create(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        return new DateRangeDto
        {
            TeacherId = teacherId,
            StartDate = startDate,
            EndDate = endDate,
            Days = days,
            ExcludeCourseId = excludeCourseId
        };
    } 
}