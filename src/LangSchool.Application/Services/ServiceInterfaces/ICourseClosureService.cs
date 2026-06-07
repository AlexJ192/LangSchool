using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ICourseClosureService
{
    public void FinishCourse(long courseId);
    public long RescheduleFinishedCourse(CourseDisplayDto dto);
}