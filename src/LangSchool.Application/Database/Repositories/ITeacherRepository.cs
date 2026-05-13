using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ITeacherRepository
{
    Teacher? GetById(long id);
    Teacher? GetByEmail(string email);
    long Insert(Teacher teacher);
    int Update(Teacher teacher);
    int Delete(Teacher teacher);
    List<Teacher> GetAllTeachers();
    //bool HasActiveCourse(Teacher teacher);
    //bool HasExamCourse(Teacher teacher);
}