using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IStudentPerformanceRepository
{
    List<StudentPerformance> GetStudentPerformanceForCourse(long courseId);
    List<Course> GetFinishedCourses();
}

public class StudentPerformance
{
    public long StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int PenaltyPoints { get; set; }
    public double Score { get; set; }
}