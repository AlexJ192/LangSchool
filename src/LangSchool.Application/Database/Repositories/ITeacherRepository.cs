using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ITeacherRepository
{
    Teacher? GetById(long id);
    Teacher? GetByEmail(string email);
    void Insert(Teacher teacher);
    void Update(Teacher teacher);
    void Delete(Teacher teacher);
    List<Teacher> GetAllTeachers();
    bool HasActiveCourse(Teacher teacher);
    bool HasExamCourse(Teacher teacher);
}