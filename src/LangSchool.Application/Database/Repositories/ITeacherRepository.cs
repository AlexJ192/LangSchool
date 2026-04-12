using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ITeacherRepository
{
    Teacher? GetByEmail(string email);
    void Add(Teacher teacher);
    void Update(Teacher teacher);
    void Delete(Teacher teacher);
}