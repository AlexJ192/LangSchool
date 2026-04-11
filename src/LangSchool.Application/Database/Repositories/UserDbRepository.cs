using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository
{
    public (long Id, Role Role)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id, role FROM users WHERE email = @email AND password = @password";

        IDbDataParameter emailParam = command.CreateParameter();
        emailParam.ParameterName = "@email";
        emailParam.Value = email;
        command.Parameters.Add(emailParam);

        IDbDataParameter passwordParam = command.CreateParameter();
        passwordParam.ParameterName = "@password";
        passwordParam.Value = password;
        command.Parameters.Add(passwordParam);

        using IDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            long id = Convert.ToInt64(reader["id"]);
            Role role = (Role)Convert.ToInt32(reader["role"]);
            return (id, role);
        }

        return null;
    }
}
