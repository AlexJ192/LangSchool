using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionService
{
    private readonly ExamSessionDbRepository _sessionRepository;
    private static readonly TimeSpan MIN_UPDATE_NOTICE = TimeSpan.FromDays(14);
    private static readonly TimeSpan EXAM_DURATION = TimeSpan.FromHours(4);

    public ExamSessionService(ExamSessionDbRepository? examSessionRepository = null)
    {
        _sessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
    }

    public ExamSession CreateSession(
        long teacherId,
        string language,
        LanguageLevel languageLevel,
        DateTime examDateTime,
        int maxStudents)
    {
        var session = new ExamSession(
            id: 0,
            teacherId: teacherId,
            language: language,
            languageLevel: languageLevel,
            examDateTime: examDateTime,
            maxStudents: maxStudents,
            status: ExamSessionStatus.Scheduled);

        ValidateSessionOverlap(session);
        // TODO: Check for Teacher ExamSession vs Course overlap

        long createdId = _sessionRepository.Insert(session);
        return _sessionRepository.FindById(createdId);
    }

    public ExamSession UpdateSession(
        long id,
        long teacherId,
        string language,
        LanguageLevel languageLevel,
        DateTime examDateTime,
        int maxStudents)
    {
        return UpdateSession(
            id: id,
            teacherId: teacherId,
            language: language,
            languageLevel: languageLevel,
            examDateTime: examDateTime,
            maxStudents: maxStudents, 
            status: null);
    }

    public ExamSession CancelSession(long id)
    {
        var existingSession = _sessionRepository.FindById(id);
        ValidateSessionCanBeUpdated(existingSession);
        ValidateSessionIsNotCanceled(existingSession);

        return UpdateSession(id, status: ExamSessionStatus.Cancelled);
    }

    public void DeleteSession(long id)
    {
        var existingSession = _sessionRepository.FindById(id);
        ValidateSessionCanBeUpdated(existingSession);

        _sessionRepository.Delete(id);
    }

    private ExamSession UpdateSession(
        long id,
        long? teacherId = null,
        string? language = null,
        LanguageLevel? languageLevel = null,
        DateTime? examDateTime = null,
        int? maxStudents = null, ExamSessionStatus? status = null)
    {
        var existingSession = _sessionRepository.FindById(id);
        ValidateSessionCanBeUpdated(existingSession);
        ValidateSessionIsNotCanceled(existingSession);

        var updatedSession = new ExamSession(
            id: id,
            teacherId: teacherId ?? existingSession.TeacherId,
            language: language ?? existingSession.Language,
            languageLevel: languageLevel ?? existingSession.LanguageLevel,
            examDateTime: examDateTime ?? existingSession.ExamDateTime,
            maxStudents: maxStudents ?? existingSession.MaxStudents,
            status: status ?? existingSession.Status);

        if (!updatedSession.isCancelled())
        {
            ValidateSessionOverlap(updatedSession, excludeSessionId: id);
        }
        // TODO: Check for Teacher ExamSession vs Course overlap

        _sessionRepository.Update(updatedSession);
        return _sessionRepository.FindById(id);
    }

    private static void ValidateSessionCanBeUpdated(ExamSession existingSession)
    {
        var remainingTime = existingSession.ExamDateTime - DateTime.Now;
        if (remainingTime < MIN_UPDATE_NOTICE)
        {
            throw new InvalidOperationException("Ispitni termin može da se menja samo najmanje dve nedelje unapred.");
        }
    }

    private static void ValidateSessionIsNotCanceled(ExamSession existingSession)
    {
        if (existingSession.isCancelled())
        {
            throw new InvalidOperationException("Otkazani ispitni termin ne može da se menja.");
        }
    }

    private void ValidateSessionOverlap(ExamSession session, long? excludeSessionId = null)
    {
        var start = session.ExamDateTime;
        var end = session.ExamDateTime + EXAM_DURATION;
        if (_sessionRepository.HasOverlappingSessions(start, end, excludeSessionId))
        {
            throw new InvalidOperationException("Ispitni termin se preklapa sa postojećim terminom.");
        }
    }
}
