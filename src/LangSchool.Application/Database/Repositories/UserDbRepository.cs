using System.Data;

namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository
{
    public long? GetIdByCredentials(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id FROM users WHERE email = @email AND password = @password";

        IDbDataParameter emailParam = command.CreateParameter();
        emailParam.ParameterName = "@email";
        emailParam.Value = email;
        command.Parameters.Add(emailParam);

        IDbDataParameter passwordParam = command.CreateParameter();
        passwordParam.ParameterName = "@password";
        passwordParam.Value = password;
        command.Parameters.Add(passwordParam);

        object? result = command.ExecuteScalar();

        if (result != null)
        {
            return Convert.ToInt64(result);
        }

        return null;
    }
}
