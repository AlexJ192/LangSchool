namespace LangSchool.Application.Domain;

public class CourseRecommendation
{
    public Course Course { get; set; } = null!;
    public string RecommendationReason { get; set; } = string.Empty;
    public CourseRecommendation(Course course, string reason)
    {
        Course = course;
        RecommendationReason = reason;
    }
    
    public string Language => Course?.Language ?? "Nepoznat";
    public string LanguageLevel => Course?.LanguageLevel.ToString() ?? "?";
    public DateOnly StartDate => Course?.StartDate ?? default;
    public int DurationInWeeks => Course?.DurationInWeeks ?? 0;
    public long Id => Course?.Id ?? 0;
}