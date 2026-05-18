namespace LangSchool.Application.Domain;

public enum ExamSessionStatus
{
    Scheduled = 0,
    Active = 1,
    Finished = 2,
    Cancelled = 3
}

public class ExamSession
{
    public long Id { get; private set; }
    public long TeacherId { get; private set; }
    public string Language { get; private set; }
    public LanguageLevel LanguageLevel { get; private set; }
    public DateTime ExamDateTime { get; private set; }
    public int MaxStudents { get; private set; }
    public int CurrentEnrolled { get; set; } = 0;
    public ExamSessionStatus Status { get; private set; }

    public ExamSession(
        long id,
        long teacherId,
        string language,
        LanguageLevel languageLevel,
        DateTime examDateTime,
        int maxStudents,
        ExamSessionStatus status = ExamSessionStatus.Scheduled)
    {
        Id = id;
        TeacherId = teacherId;
        Language = language;
        LanguageLevel = languageLevel;
        ExamDateTime = examDateTime;
        MaxStudents = maxStudents;
        Status = status;
    }

    public bool IsCancelled() => Status == ExamSessionStatus.Cancelled;
}
