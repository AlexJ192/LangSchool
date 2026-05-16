namespace LangSchool.Application.Database.Repositories;

public interface IPenaltyPointsRepository
{
    bool HasThreeOrMorePenaltyPoints(long studentId);
    bool IsStudentBlocked(long studentId);
    void BlockStudent(long studentId);
    void UnblockStudent(long studentId);
    void ReducePenaltyPointsMonthly();
    int GetPenaltyPoints(long studentId);
}