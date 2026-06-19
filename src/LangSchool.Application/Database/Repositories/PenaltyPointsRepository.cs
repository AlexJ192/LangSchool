using System.Data;

namespace LangSchool.Application.Database.Repositories;

public class PenaltyPointsRepository:BaseRepository
{
    public static void AddPenaltyPoint(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO penalty_points(student_id,course_id) VALUES (@studentId,@courseId);";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        command.ExecuteScalar();
    }
}