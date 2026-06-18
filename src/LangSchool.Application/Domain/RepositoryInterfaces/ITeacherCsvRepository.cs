using LangSchool.Application.Domain;

namespace LangSchool.Application.Domain.RepositoryInterfaces;

public interface ITeacherCsvRepository
{
    long Insert(Teacher teacher);
    int Update(Teacher teacher);
    int Delete(Teacher teacher);
    void SynchronizeWithDatabase(List<Teacher> teachers);
}