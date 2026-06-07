using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ICourseService
{
    public CourseDisplayDto CreateCourse(CourseInputDto dto);
    public CourseDisplayDto UpdateCourse(CourseInputDto dto);
    public int DeleteCourse(long courseId);
    public int CancelCourse(long courseId);
    
}