using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IStudentRepository
{
    long Insert(Student student);
    int Update(Student student);
    void Delete(long studentId);
    Student? GetById(long id);
    Student? GetByEmail(string email);
    bool HasActiveCourseOrExam(long studentId);
}
