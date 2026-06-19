using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface ITeacherCsvRepository
{
    Teacher? GetById(long id);
    Teacher? GetByEmail(string email);
    long Insert(Teacher teacher);
    int Update(Teacher teacher);
    int Delete(Teacher teacher);
    List<Teacher> GetAllTeachers();
    void SynchronizeWithDatabase(List<Teacher> teachers);
}