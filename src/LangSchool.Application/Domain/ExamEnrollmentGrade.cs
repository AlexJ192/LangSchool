namespace LangSchool.Application.Domain;

public class ExamEnrollmentGrade
{
    public const int ReadingExamMaxPoints = 60;
    public const int WritingExamMaxPoints = 60;
    public const int ListeningExamMaxPoints = 40;
    public const int OralExamMaxPoints = 50;

    public long StudentId { get; set; }
    public int ReadingExamPoints { get; set; }
    public int WritingExamPoints { get; set; }
    public int ListeningExamPoints { get; set; }
    public int OralExamPoints { get; set; }
    public int TotalPoints => ReadingExamPoints + WritingExamPoints + ListeningExamPoints + OralExamPoints;

    public ExamEnrollmentGrade(
        long studentId,
        int readingExamPoints,
        int writingExamPoints,
        int listeningExamPoints,
        int oralExamPoints)
    {
        ValidateScore(readingExamPoints, ReadingExamMaxPoints, nameof(readingExamPoints));
        ValidateScore(writingExamPoints, WritingExamMaxPoints, nameof(writingExamPoints));
        ValidateScore(listeningExamPoints, ListeningExamMaxPoints, nameof(listeningExamPoints));
        ValidateScore(oralExamPoints, OralExamMaxPoints, nameof(oralExamPoints));

        StudentId = studentId;
        ReadingExamPoints = readingExamPoints;
        WritingExamPoints = writingExamPoints;
        ListeningExamPoints = listeningExamPoints;
        OralExamPoints = oralExamPoints;
    }

    private static void ValidateScore(int value, int max, string paramName)
    {
        if (value < 0 || value > max)
        {
            throw new ArgumentOutOfRangeException(paramName, $"{paramName} must be between 0 and {max}.");
        }
    }
}
