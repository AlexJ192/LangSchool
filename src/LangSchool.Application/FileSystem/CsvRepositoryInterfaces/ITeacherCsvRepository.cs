using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface ITeacherCsvRepository
{
    long Insert(Teacher teacher);
    int Update(Teacher teacher);
    int Delete(Teacher teacher);
    void SynchronizeWithDatabase(List<Teacher> teachers);
}