using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamSessionDbRepository
{
    ExamSession GetById(long id);
    List<ExamSession> GetByTeacherId(long teacherId);
    List<ExamSession> GetAvailableSessions();
    long Insert(ExamSession examSession);
    void Update(ExamSession examSession);
    void Delete(long id);
    bool HasOverlappingSessions(DateTime start, DateTime end, long? excludeSessionId = null);
}
