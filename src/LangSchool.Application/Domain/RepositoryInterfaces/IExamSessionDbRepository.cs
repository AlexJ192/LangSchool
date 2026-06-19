using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamSessionDbRepository
{
    ExamSession GetById(long id);
    List<ExamSession> GetByTeacherId(long teacherId);
    List<ExamSession> GetAllSessions();
    long Insert(ExamSession examSession);
    int Update(ExamSession examSession);
    int Delete(long id);
    bool HasOverlappingSessions(DateTime start, DateTime end, long? excludeSessionId = null);
    int GetEnrollmentCount(long examId);
    void UndoTeacher(long examId);
}
