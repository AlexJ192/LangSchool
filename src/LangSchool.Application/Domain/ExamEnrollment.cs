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
    public int? TotalPoints => ReadingExamPoints.HasValue &&
                               WritingExamPoints.HasValue &&
                               ListeningExamPoints.HasValue &&
                               OralExamPoints.HasValue
        ? ReadingExamPoints.Value + WritingExamPoints.Value + ListeningExamPoints.Value + OralExamPoints.Value
        : null;

    public ExamEnrollment(
        long studentId,
        long examId,
        ExamEnrollmentStatus status = ExamEnrollmentStatus.Pending,
        int? readingExamPoints = null,
        int? writingExamPoints = null,
        int? listeningExamPoints = null,
        int? oralExamPoints = null)
    {
        ValidateOptionalScore(readingExamPoints, ReadingExamMaxPoints, nameof(readingExamPoints));
        ValidateOptionalScore(writingExamPoints, WritingExamMaxPoints, nameof(writingExamPoints));
        ValidateOptionalScore(listeningExamPoints, ListeningExamMaxPoints, nameof(listeningExamPoints));
        ValidateOptionalScore(oralExamPoints, OralExamMaxPoints, nameof(oralExamPoints));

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

    public void GradeExam(ExamEnrollmentGrade grade)
    {
        if (grade.StudentId != StudentId)
        {
            throw new InvalidOperationException("Ocena se može dodeliti samo odgovarajućem studentu.");
        }

        ValidateScore(grade.ReadingExamPoints, ReadingExamMaxPoints, nameof(grade.ReadingExamPoints));
        ValidateScore(grade.WritingExamPoints, WritingExamMaxPoints, nameof(grade.WritingExamPoints));
        ValidateScore(grade.ListeningExamPoints, ListeningExamMaxPoints, nameof(grade.ListeningExamPoints));
        ValidateScore(grade.OralExamPoints, OralExamMaxPoints, nameof(grade.OralExamPoints));

        ReadingExamPoints = grade.ReadingExamPoints;
        WritingExamPoints = grade.WritingExamPoints;
        ListeningExamPoints = grade.ListeningExamPoints;
        OralExamPoints = grade.OralExamPoints;

        int totalPoints = grade.ReadingExamPoints + grade.WritingExamPoints + grade.ListeningExamPoints + grade.OralExamPoints;
        bool passed = grade.ReadingExamPoints >= ReadingExamMaxPoints / 2 &&
                      grade.WritingExamPoints >= WritingExamMaxPoints / 2 &&
                      grade.ListeningExamPoints >= ListeningExamMaxPoints / 2 &&
                      grade.OralExamPoints >= OralExamMaxPoints / 2 &&
                      totalPoints >= 160;

        Status = passed ? ExamEnrollmentStatus.Passed : ExamEnrollmentStatus.Failed;
    }

    private static void ValidateOptionalScore(int? value, int max, string paramName)
    {
        if (!value.HasValue)
        {
            return;
        }

        ValidateScore(value.Value, max, paramName);
    }

    private static void ValidateScore(int value, int max, string paramName)
    {
        if (value < 0 || value > max)
        {
            throw new ArgumentOutOfRangeException(paramName, $"{paramName} must be between 0 and {max}.");
        }
    }
}
