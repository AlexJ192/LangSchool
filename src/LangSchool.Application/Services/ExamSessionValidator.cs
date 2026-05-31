using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamSessionValidator
{
    private readonly IExamSessionDbRepository _sessionRepository;
    private readonly CourseValidator _courseValidator;
    private static readonly TimeSpan MIN_UPDATE_NOTICE = TimeSpan.FromDays(14);

    public ExamSessionValidator(
        IExamSessionDbRepository examSessionRepository,
        CourseValidator? courseValidator = null,
        ICourseRepository? courseRepository = null)
    {
        _sessionRepository = examSessionRepository;
        _courseValidator = courseValidator ?? new CourseValidator(courseRepository ?? new CourseDbRepository(), examSessionRepository);
    }

    public void ValidateSessionCanBeUpdated(ExamSession existingSession)
    {
        var remainingTime = existingSession.ExamDateTime - DateTime.Now;
        if (remainingTime < MIN_UPDATE_NOTICE)
        {
            throw new InvalidOperationException("Ispitni termin može da se menja samo najmanje dve nedelje unapred.");
        }
    }

    public void ValidateSessionIsNotCanceled(ExamSession existingSession)
    {
        if (existingSession.IsCancelled())
        {
            throw new InvalidOperationException("Otkazani ispitni termin ne može da se menja.");
        }
    }

    public void ValidateSessionIsConfirmed(ExamSession existingSession)
    {
        if (!existingSession.IsConfirmed())
        {
            throw new InvalidOperationException("Ispitni termin mora biti potvrđen pre pokretanja.");
        }
    }

    public void ValidateSessionIsActive(ExamSession existingSession)
    {
        if (!existingSession.IsActive())
        {
            throw new InvalidOperationException("Ispitni termin mora biti aktivan pre završetka.");
        }
    }

    public void ValidateSessionIsFinished(ExamSession existingSession)
    {
        if (!existingSession.IsFinished())
        {
            throw new InvalidOperationException("Ispitni termin mora biti završen pre ocenjivanja.");
        }
    }

    public void ValidateSessionStartTime(ExamSession existingSession)
    {
        if (DateTime.Now < existingSession.ExamDateTime)
        {
            throw new InvalidOperationException("Ispitni termin ne može da se pokrene pre zakazanog vremena.");
        }
    }

    public void ValidateSessionFinishTime(ExamSession existingSession)
    {
        if (DateTime.Now < existingSession.ExamDateTime + ExamSession.DURATION)
        {
            throw new InvalidOperationException("Ispitni termin ne može da se završi pre isteka trajanja ispita.");
        }
    }

    public void ValidateSessionOverlap(ExamSession session, long? excludeSessionId = null)
    {
        var start = session.ExamDateTime;
        var end = session.ExamDateTime + ExamSession.DURATION;
        if (_sessionRepository.HasOverlappingSessions(start, end, excludeSessionId))
        {
            throw new InvalidOperationException("Ispitni termin se preklapa sa postojećim terminom.");
        }
    }

    public void ValidateTeacherCourseOverlap(ExamSession session)
    {
        var examDate = DateOnly.FromDateTime(session.ExamDateTime);
        var day = CourseValidator.MapDayToClassDay(session.ExamDateTime.DayOfWeek);

        bool hasConflict = _courseValidator.HasScheduleConflict(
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
}
