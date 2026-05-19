namespace LangSchool.Application.Domain;

public class ExamEnrollmentGrade
{
    public required long StudentId { get; init; }
    public required int ReadingExamPoints { get; init; }
    public required int WritingExamPoints { get; init; }
    public required int ListeningExamPoints { get; init; }
    public required int OralExamPoints { get; init; }
}
