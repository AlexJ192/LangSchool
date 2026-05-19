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
}