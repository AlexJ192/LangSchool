using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services;

public class TeacherValidator
{
    public bool CanTeach(Teacher teacher, CourseDisplayDto course)
    {
        var tempCourse = Course.CreateNew(course.TeacherId, course.Language, course.LanguageLevel, course.DurationInWeeks, course.ClassDays, course.StartDate, course.IsOnline, course.MaxStudents, course.CreatedByDirector);
        return teacher.CanTeach(tempCourse);
    }
    public void ValidateTeacherSuitability(Teacher teacher, CourseDisplayDto course)
    {
        if (!CanTeach(teacher, course)) throw new CourseValidator.CourseValidationException($"Predavač {teacher.Name} {teacher.Surname} ne može predavati kurs {course.Language} {course.LanguageLevel}! Proverite jezik i nivo.");
    }
    public void ValidateIsOwner(CourseDisplayDto course, long teacherId)
    {
        if (course.TeacherId != teacherId) throw new CourseValidator.CourseValidationException("Ne možete da upravljate prijavama na ovaj kurs.");
    }
}