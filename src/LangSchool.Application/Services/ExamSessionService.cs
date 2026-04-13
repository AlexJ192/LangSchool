using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionService
{
    private readonly ExamSessionRepository _sessionRepository;
    private static readonly TimeSpan EXAM_DURATION = TimeSpan.FromHours(4);

    public ExamSessionService(ExamSessionRepository? examSessionRepository = null)
    {
        _sessionRepository = examSessionRepository ?? new ExamSessionRepository();
    }

    public ExamSession CreateSession(
        long teacherId,
        string language,
        LanguageLevel languageLevel,
        DateTime examDateTime,
        int maxStudents,
        ExamSessionStatus status = ExamSessionStatus.Scheduled)
    {
        var session = new ExamSession(
            id: 0,
            teacherId: teacherId,
            language: language,
            languageLevel: languageLevel,
            examDateTime: examDateTime,
            maxStudents: maxStudents,
            status: status);

        ValidateSessionOverlap(session);
        // TODO: Check for Teacher ExamSession vs Course overlap

        long createdId = _sessionRepository.Insert(session);
        return _sessionRepository.FindById(createdId);
    }

    private void ValidateSessionOverlap(ExamSession session)
    {
        var start = session.ExamDateTime;
        var end = session.ExamDateTime + EXAM_DURATION;
        if (_sessionRepository.HasOverlapingSessions(start, end))
        {
            throw new InvalidOperationException("The exam session overlaps with an existing session.");
        }
    }
}
