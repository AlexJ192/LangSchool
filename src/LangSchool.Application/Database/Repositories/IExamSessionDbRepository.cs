using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamSessionDbRepository
{
    ExamSession FindById(long id);
    List<ExamSession> FindByTeacherId(long teacherId);
    List<ExamSession> FindAvailableSessions();
    long Insert(ExamSession examSession);
    void Update(ExamSession examSession);
    void Delete(long id);
    bool HasOverlappingSessions(DateTime start, DateTime end, long? excludeSessionId = null);
}
