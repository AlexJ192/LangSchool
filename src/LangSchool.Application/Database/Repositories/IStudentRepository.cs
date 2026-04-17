using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IStudentRepository
{
    int Delete(long userId);
    int Update(Student student);
    Student? GetById(long id);
    public Student? GetByEmail(string email);
    long Insert(Student student);
    bool HasActiveCourse(Student student);
    bool HasExamCourse(Student student);
    List<Student> GetAllStudents();
}