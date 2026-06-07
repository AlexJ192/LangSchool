using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ICourseQueryService
{
    public List<CourseDisplayDto> GetCoursesByTeacher(long teacherId);
    public List<CourseDisplayDto> GetAvailableCourses();
    public List<CourseDisplayDto> GetAllCourses(CourseFilterDto? filter = null);
    public CourseDisplayDto GetExistingCourse(long courseId);
    public CourseDisplayDto? GetCourseById(long id);
    public List<CourseDisplayDto> GetClosingCourses(long userId);
}