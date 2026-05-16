using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class PenaltyPointsDbRepository : BaseRepository, IPenaltyPointsRepository
{
    public bool HasThreeOrMorePenaltyPoints(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT penalty_points FROM students WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        return Convert.ToInt32(command.ExecuteScalar()) >= 3;
    }

    public bool IsStudentBlocked(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT is_blocked FROM students WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        return Convert.ToBoolean(command.ExecuteScalar());
    }

    public void BlockStudent(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET is_blocked = true WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    
    public void UnblockStudent(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET is_blocked = false, penalty_points = penalty_points - 1 WHERE id = @studentId AND penalty_points > 0";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    
    public void ReducePenaltyPointsMonthly()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET penalty_points = penalty_points - 1 WHERE is_blocked = false AND penalty_points > 0";
        command.ExecuteNonQuery();
    }

    public int GetPenaltyPoints(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT penalty_points FROM students WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        return Convert.ToInt32(command.ExecuteScalar());
    }
}