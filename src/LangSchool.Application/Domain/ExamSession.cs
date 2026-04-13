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
    public DateTime ExamDate { get; private set; }
    public int MaxStudents { get; private set; }
    public ExamSessionStatus Status { get; private set; }

    public ExamSession(
        long id,
        long teacherId,
        string language,
        LanguageLevel languageLevel,
        DateTime examDate,
        int maxStudents,
        ExamSessionStatus status = ExamSessionStatus.Scheduled)
    {
        Id = id;
        TeacherId = teacherId;
        Language = language;
        LanguageLevel = languageLevel;
        ExamDate = examDate;
        MaxStudents = maxStudents;
        Status = status;
    }
}
