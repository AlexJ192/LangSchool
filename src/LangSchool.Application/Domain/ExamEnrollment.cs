namespace LangSchool.Application.Domain;

public enum ExamEnrollmentStatus
{
    Pending = 0,
    Rejected = 1,
    Accepted = 2,
    Passed = 3,
    Failed = 4
}

public class ExamEnrollment
{
    public const int ReadingExamMaxPoints = 60;
    public const int WritingExamMaxPoints = 60;
    public const int ListeningExamMaxPoints = 40;
    public const int OralExamMaxPoints = 50;

    public long StudentId { get; private set; }
    public long ExamId { get; private set; }
    public ExamEnrollmentStatus Status { get; private set; }
    public int? ReadingExamPoints { get; private set; }
    public int? WritingExamPoints { get; private set; }
    public int? ListeningExamPoints { get; private set; }
    public int? OralExamPoints { get; private set; }

    public ExamEnrollment(
        long studentId,
        long examId,
        ExamEnrollmentStatus status = ExamEnrollmentStatus.Pending,
        int? readingExamPoints = null,
        int? writingExamPoints = null,
        int? listeningExamPoints = null,
        int? oralExamPoints = null)
    {
        StudentId = studentId;
        ExamId = examId;
        Status = status;
        ReadingExamPoints = readingExamPoints;
        WritingExamPoints = writingExamPoints;
        ListeningExamPoints = listeningExamPoints;
        OralExamPoints = oralExamPoints;
    }
 
    public void Accept()
    {
        Status = ExamEnrollmentStatus.Accepted;
    }

    public bool IsPending() => Status == ExamEnrollmentStatus.Pending;
}
