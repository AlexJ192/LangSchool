using System.Data;

namespace LangSchool.Application.Database.Repositories;

public class ConfigDbRepository : BaseRepository, IConfigRepository
{
    public DateTime? GetLastPenaltyReductionDate()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT monthly_penalty_last_run FROM config LIMIT 1";
        
        object? result = command.ExecuteScalar();
        if (result == null || result == DBNull.Value)
            return null;
            
        return ConvertToDate(result);
    }
    public void UpdateLastPenaltyReductionDate(DateTime date)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE config SET monthly_penalty_last_run = @date";
        AddParameter(command, "date", date);
        command.ExecuteNonQuery();
    }
}