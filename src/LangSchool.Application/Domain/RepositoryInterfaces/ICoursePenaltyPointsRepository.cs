namespace LangSchool.Application.Database.Repositories;

public interface ICoursePenaltyPointsRepository
{
    public List<PenaltyPointsData> GetPointsByCourse();
    public List<GroupedPenaltyPoints> GetPointsByGroup();
    public double GetCorrelationByCourse();
    public double GetCorrelationByGroup();
}

public class PenaltyPointsData
{
    public long CourseId { get; set; }
    public string Language { get; set; } = string.Empty;
    public int TotalPenaltyPoints { get; set; }
    public float AverageGrade { get; set; }
}

public class GroupedPenaltyPoints
{
    public int PenaltyPoints { get; set; }
    public float AverageGrade { get; set; }
    public int StudentCount { get; set; }
    public int GradedEnrollments { get; set; }
}