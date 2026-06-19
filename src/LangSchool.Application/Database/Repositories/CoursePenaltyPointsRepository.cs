using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class CoursePenaltyPointsRepository: BaseRepository, ICoursePenaltyPointsRepository
{
    public List<PenaltyPointsData> GetPointsByCourse() {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT course_id, language, language_level, total_penalty_points, average 
        FROM penalty_points_data; ";
        
        var results = new List<PenaltyPointsData>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) { 
            results.Add(new PenaltyPointsData {
                CourseId = Convert.ToInt64(reader["course_id"]),
                Language = $"{reader["language"]} {reader["language_level"]}",
                TotalPenaltyPoints = Convert.ToInt32(reader["total_penalty_points"]),
                AverageGrade = Convert.ToSingle(reader["average"])
            });
        } return results; }
    public List<GroupedPenaltyPoints> GetPointsByGroup() {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT penalty_points, average_grade, student_count, graded_enrollments 
        FROM grouped_penalty_points; ";
        
        var results = new List<GroupedPenaltyPoints>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) { 
            results.Add(new GroupedPenaltyPoints {
                PenaltyPoints = Convert.ToInt32(reader["penalty_points"]),
                AverageGrade = Convert.ToSingle(reader["average_grade"]),
                StudentCount = Convert.ToInt32(reader["student_count"]),
                GradedEnrollments = Convert.ToInt32(reader["graded_enrollments"])
            });
        } return results; }
    
    public double GetCorrelationByGroup()
    {
        List<PenaltyPointsData> data = GetPointsByCourse();
        if (data == null || data.Count < 2)
            return 0;

        int n = data.Count;

        double sumX = 0;
        double sumY = 0;
        double sumXY = 0;
        double sumX2 = 0;
        double sumY2 = 0;

        foreach (var item in data)
        {
            double x = item.TotalPenaltyPoints;
            double y = item.AverageGrade;

            sumX += x;
            sumY += y;
            sumXY += x * y;
            sumX2 += x * x;
            sumY2 += y * y;
        }

        double numerator =
            n * sumXY - sumX * sumY;

        double denominator =
            Math.Sqrt(
                (n * sumX2 - sumX * sumX) *
                (n * sumY2 - sumY * sumY));

        if (denominator == 0)
            return 0;

        return numerator / denominator;
    }

    public double GetCorrelationByCourse()
    {
        List<GroupedPenaltyPoints> data = GetPointsByGroup();
        if (data == null || data.Count < 2)
            return 0;

        int n = data.Count;

        double sumX = 0;
        double sumY = 0;
        double sumXY = 0;
        double sumX2 = 0;
        double sumY2 = 0;

        foreach (var item in data)
        {
            double x = item.PenaltyPoints;
            double y = item.AverageGrade;

            sumX += x;
            sumY += y;
            sumXY += x * y;
            sumX2 += x * x;
            sumY2 += y * y;
        }

        double numerator =
            n * sumXY - sumX * sumY;

        double denominator =
            Math.Sqrt(
                (n * sumX2 - sumX * sumX) *
                (n * sumY2 - sumY * sumY));

        if (denominator == 0)
            return 0;

        return numerator / denominator;
    }
}