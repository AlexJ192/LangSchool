using System.Data;

namespace LangSchool.Application.Database.Repositories;

public abstract class BaseRepository
{
    protected static IDbConnection CreateConnection()
    {
        return PostgresConnection.CreateConnection();
    }

    protected static void AddParameter(IDbCommand command, string name, object? value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    protected static DateTime ConvertToDateTime(object value)
    {
        if (value is DateOnly dateOnly)
            return dateOnly.ToDateTime(TimeOnly.MinValue);

        if (value is DateTime dateTime)
            return dateTime;

        return Convert.ToDateTime(value);
    }
    
}