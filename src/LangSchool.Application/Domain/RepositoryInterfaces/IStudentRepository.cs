using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IStudentRepository
{
    long Insert(Student student);
    int Update(Student student);
    int Delete(long studentId);
    Student? GetById(long id);
    Student? GetByEmail(string email);
    List<Student> GetAll();
    bool HasThreeOrMorePenaltyPoints(long studentId);
    bool IsStudentBlocked(long studentId);
    void BlockStudent(long studentId);
    void UnblockStudent(long studentId);
    void ReducePenaltyPointsMonthly();
    void IncrementPenaltyPoints(long studentId);
}
