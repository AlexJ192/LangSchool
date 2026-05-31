using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services.Mappers;

public static class CourseMapper
{
    public static Course ToDomain(CourseInputDto dto)
    {
        return Course.CreateNew(dto.TeacherId, dto.Language, dto.LanguageLevel, dto.DurationInWeeks, dto.ClassDays, dto.StartDate, dto.IsOnline, dto.MaxStudents, dto.CreatedByDirector);
    }
    public static Course ToDomain(CourseInputDto dto, CourseStatus existingStatus)
    {
        if (!dto.Id.HasValue) throw new ArgumentException("ID je obavezan za update operaciju");
        return Course.LoadFromDatabase(dto.Id.Value, dto.TeacherId, dto.Language, dto.LanguageLevel, dto.DurationInWeeks, dto.ClassDays, dto.StartDate, dto.IsOnline, dto.MaxStudents, existingStatus, dto.CreatedByDirector);
    }
    public static CourseDisplayDto ToDisplayDto(Course course, int currentEnrollments = 0, string teacherName = "")
    {
        return new CourseDisplayDto
        {
            Id = course.Id, TeacherId = course.TeacherId, TeacherName = teacherName, Language = course.Language, LanguageLevel = course.LanguageLevel, DurationInWeeks = course.DurationInWeeks, ClassDays = course.ClassDays, StartDate = course.StartDate, EndDate = course.EndDate, IsOnline = course.IsOnline, MaxStudents = course.MaxStudents, Status = course.Status, CreatedByDirector = course.DirectorCreated, CanBeUpdated = course.CanBeUpdated, CurrentEnrollments = currentEnrollments
        };
    }
    public static List<CourseDisplayDto> ToDisplayDtoList(
        IEnumerable<Course> courses, 
        Func<long, int> getEnrollmentCount,
        Func<long, string> getTeacherName)
    {
        return courses.Select(course => ToDisplayDto(course,getEnrollmentCount(course.Id), getTeacherName(course.TeacherId)
        )).ToList();
    }
}