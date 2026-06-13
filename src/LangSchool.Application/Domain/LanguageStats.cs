namespace LangSchool.Application.Domain;

public class LanguageStats
{
    public string Language { get; set; } = string.Empty;
    public int CourseCount { get; set; }
    public int ExamCount { get; set; }
    public double AveragePenaltyPoints { get; set; }
    public double AverageEarnedPoints { get; set; }
    public int UniqueStudentsCount { get; set; }
}