using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ITeacherService
{
    public Teacher? GetById(long teacherId);
    List<Teacher> GetAllTeachers();
    long CreateTeacher(Teacher teacher);
    int UpdateTeacher(Teacher teacher);
    int DeleteTeacher(Teacher teacher);
    bool HasActiveCourse(Teacher teacher);
    bool HasFutureExam(Teacher teacher);
    List<Teacher> GetTeachersByLanguageAndLevel(string language, LanguageLevel level, ClassDays days, DateOnly startDate, int durationInWeeks);
    double GetTeacherAverageRating(long teacherId);
    public void ReplaceTeacher(long courseId, long newTeacherId);
    public void UndoTeacher(long courseId);
}