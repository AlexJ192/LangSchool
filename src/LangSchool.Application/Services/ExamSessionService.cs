using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionService
{
    private readonly ExamSessionDbRepository _sessionRepository;
    private readonly CourseService _courseService;
    private readonly ExamSessionValidator _validator;

    public ExamSessionService(
        ExamSessionDbRepository? examSessionRepository = null,
        CourseService? courseService = null)
    {
        _sessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _courseService = courseService ?? new CourseService(new CourseDbRepository());
        _validator = new ExamSessionValidator(_sessionRepository);
    }

    public List<ExamSession> GetAvailableSessions()
    {
        var oneMonthFromNow = DateTime.Now.AddMonths(1);
        return GetAll().Where(session =>
            session.Status == ExamSessionStatus.Scheduled &&
            session.ExamDateTime >= oneMonthFromNow &&
            _sessionRepository.GetEnrollmentCount(session.Id) < session.MaxStudents).ToList();
    }

    public List<ExamSession> GetAll(long? teacherId = null)
    {
        return teacherId.HasValue
            ? _sessionRepository.GetByTeacherId(teacherId.Value)
            : _sessionRepository.GetAllSessions();
    }

    public ExamSession Create(long teacherId, string language, LanguageLevel languageLevel, DateTime examDateTime, int maxStudents)
    {
        var session = new ExamSession(
            id: 0,
            teacherId: teacherId,
            language: language,
            languageLevel: languageLevel,
            examDateTime: examDateTime,
            maxStudents: maxStudents,
            status: ExamSessionStatus.Scheduled);

        _validator.ValidateSessionOverlap(session);
        _validator.ValidateTeacherCourseOverlap(session);

        long createdId = _sessionRepository.Insert(session);
        return _sessionRepository.GetById(createdId);
    }

    public ExamSession Update(long id, long teacherId, string language, LanguageLevel languageLevel, DateTime examDateTime, int maxStudents)
    {
        return UpdateInternal(
            id: id,
            teacherId: teacherId,
            language: language,
            languageLevel: languageLevel,
            examDateTime: examDateTime,
            maxStudents: maxStudents,
            status: null);
    }

    public ExamSession Cancel(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionCanBeUpdated(existingSession);
        _validator.ValidateSessionIsNotCanceled(existingSession);

        return UpdateInternal(id, status: ExamSessionStatus.Cancelled);
    }

    public ExamSession Confirm(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionIsNotCanceled(existingSession);
        existingSession.Confirm();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Start(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionIsNotCanceled(existingSession);
        _validator.ValidateSessionIsConfirmed(existingSession);
        _validator.ValidateSessionStartTime(existingSession);
        existingSession.Start();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Finish(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionIsNotCanceled(existingSession);
        _validator.ValidateSessionIsActive(existingSession);
        _validator.ValidateSessionFinishTime(existingSession);
        existingSession.Finish();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Grade(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionIsNotCanceled(existingSession);
        _validator.ValidateSessionIsFinished(existingSession);
        existingSession.Grade();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public void Delete(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionCanBeUpdated(existingSession);

        _sessionRepository.Delete(id);
    }

    private ExamSession UpdateInternal(long id, long? teacherId = null, string? language = null, LanguageLevel? languageLevel = null,
        DateTime? examDateTime = null, int? maxStudents = null, ExamSessionStatus? status = null)
    {
        var existingSession = _sessionRepository.GetById(id);
        _validator.ValidateSessionCanBeUpdated(existingSession);
        _validator.ValidateSessionIsNotCanceled(existingSession);

        var updatedSession = new ExamSession(
            id: id,
            teacherId: teacherId ?? existingSession.TeacherId,
            language: language ?? existingSession.Language,
            languageLevel: languageLevel ?? existingSession.LanguageLevel,
            examDateTime: examDateTime ?? existingSession.ExamDateTime,
            maxStudents: maxStudents ?? existingSession.MaxStudents,
            status: status ?? existingSession.Status);

        if (!updatedSession.IsCancelled())
        {
            _validator.ValidateSessionOverlap(updatedSession, excludeSessionId: id);
            _validator.ValidateTeacherCourseOverlap(updatedSession);
        }

        _sessionRepository.Update(updatedSession);
        return _sessionRepository.GetById(id);
    }

    public List<ExamSession> GetByTeacherId(long teacherId)
    {
        return GetAll(teacherId);
    }

    public ExamSession GetById(long id)
    {
        return _sessionRepository.GetById(id);
    }
}
