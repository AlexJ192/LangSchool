using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionService
{
    private readonly ExamSessionDbRepository _sessionRepository;
    private readonly CourseService _courseService;
    private readonly CourseValidator _validator;
    private static readonly TimeSpan MIN_UPDATE_NOTICE = TimeSpan.FromDays(14);

    public ExamSessionService(
        ExamSessionDbRepository? examSessionRepository = null,
        CourseService? courseService = null)
    {
        _sessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _courseService = courseService ?? new CourseService(new CourseDbRepository());
        _validator = new CourseValidator(new CourseDbRepository(), _sessionRepository);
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

        ValidateSessionOverlap(session);
        ValidateTeacherCourseOverlap(session);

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
        ValidateSessionCanBeUpdated(existingSession);
        ValidateSessionIsNotCanceled(existingSession);

        return UpdateInternal(id, status: ExamSessionStatus.Cancelled);
    }

    public ExamSession Confirm(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        ValidateSessionIsNotCanceled(existingSession);
        existingSession.Confirm();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Start(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        ValidateSessionIsNotCanceled(existingSession);
        ValidateSessionIsConfirmed(existingSession);
        ValidateSessionStartTime(existingSession);
        existingSession.Start();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Finish(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        ValidateSessionIsNotCanceled(existingSession);
        ValidateSessionIsActive(existingSession);
        ValidateSessionFinishTime(existingSession);
        existingSession.Finish();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public ExamSession Grade(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        ValidateSessionIsNotCanceled(existingSession);
        ValidateSessionIsFinished(existingSession);
        existingSession.Grade();
        _sessionRepository.Update(existingSession);
        return _sessionRepository.GetById(id);
    }

    public void Delete(long id)
    {
        var existingSession = _sessionRepository.GetById(id);
        ValidateSessionCanBeUpdated(existingSession);

        _sessionRepository.Delete(id);
    }

    private ExamSession UpdateInternal(long id, long? teacherId = null, string? language = null, LanguageLevel? languageLevel = null,
        DateTime? examDateTime = null, int? maxStudents = null, ExamSessionStatus? status = null)
    {
        var existingSession = _sessionRepository.GetById(id);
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

        if (!updatedSession.IsCancelled())
        {
            ValidateSessionOverlap(updatedSession, excludeSessionId: id);
            ValidateTeacherCourseOverlap(updatedSession);
        }

        _sessionRepository.Update(updatedSession);
        return _sessionRepository.GetById(id);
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
        if (existingSession.IsCancelled())
        {
            throw new InvalidOperationException("Otkazani ispitni termin ne može da se menja.");
        }
    }

    private static void ValidateSessionIsConfirmed(ExamSession existingSession)
    {
        if (!existingSession.IsConfirmed())
        {
            throw new InvalidOperationException("Ispitni termin mora biti potvrđen pre pokretanja.");
        }
    }

    private static void ValidateSessionIsActive(ExamSession existingSession)
    {
        if (!existingSession.IsActive())
        {
            throw new InvalidOperationException("Ispitni termin mora biti aktivan pre završetka.");
        }
    }

    private static void ValidateSessionIsFinished(ExamSession existingSession)
    {
        if (!existingSession.IsFinished())
        {
            throw new InvalidOperationException("Ispitni termin mora biti završen pre ocenjivanja.");
        }
    }

    private static void ValidateSessionStartTime(ExamSession existingSession)
    {
        if (DateTime.Now < existingSession.ExamDateTime)
        {
            throw new InvalidOperationException("Ispitni termin ne može da se pokrene pre zakazanog vremena.");
        }
    }

    private static void ValidateSessionFinishTime(ExamSession existingSession)
    {
        if (DateTime.Now < existingSession.ExamDateTime + ExamSession.DURATION)
        {
            throw new InvalidOperationException("Ispitni termin ne može da se završi pre isteka trajanja ispita.");
        }
    }

    private void ValidateSessionOverlap(ExamSession session, long? excludeSessionId = null)
    {
        var start = session.ExamDateTime;
        var end = session.ExamDateTime + ExamSession.DURATION;
        if (_sessionRepository.HasOverlappingSessions(start, end, excludeSessionId))
        {
            throw new InvalidOperationException("Ispitni termin se preklapa sa postojećim terminom.");
        }
    }

    private void ValidateTeacherCourseOverlap(ExamSession session)
    {
        var examDate = DateOnly.FromDateTime(session.ExamDateTime);
        var day = MapDayOfWeekToClassDay(session.ExamDateTime.DayOfWeek);

        bool hasConflict = _validator.HasScheduleConflict(
            teacherId: session.TeacherId,
            startDate: examDate,
            endDate: examDate.AddDays(1),
            days: day);

        if (hasConflict)
        {
            throw new InvalidOperationException(
                "Ispitni termin se preklapa sa kursom predavača u odabranom vremenskom opsegu.");
        }
    }

    private static ClassDays MapDayOfWeekToClassDay(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => ClassDays.Monday,
        DayOfWeek.Tuesday => ClassDays.Tuesday,
        DayOfWeek.Wednesday => ClassDays.Wednesday,
        DayOfWeek.Thursday => ClassDays.Thursday,
        DayOfWeek.Friday => ClassDays.Friday,
        DayOfWeek.Saturday => ClassDays.Saturday,
        DayOfWeek.Sunday => ClassDays.Sunday,
        _ => ClassDays.None
    };

    public List<ExamSession> GetByTeacherId(long teacherId)
    {
        return GetAll(teacherId);
    }

    public ExamSession GetById(long id)
    {
        return _sessionRepository.GetById(id);
    }
}
