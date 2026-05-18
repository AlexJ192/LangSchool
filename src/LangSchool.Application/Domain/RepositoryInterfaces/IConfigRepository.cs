namespace LangSchool.Application.Database.Repositories;

public interface IConfigRepository
{
    DateTime? GetLastPenaltyReductionDate();
    void UpdateLastPenaltyReductionDate(DateTime date);
}