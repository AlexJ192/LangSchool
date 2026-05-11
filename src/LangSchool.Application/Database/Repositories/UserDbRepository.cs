using System.Data;
using LangSchool.Application.Domain;


namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository : IUserRepository
{
    public (long Id, Role Role, bool IsDeleted)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT id, role, is_deleted FROM users WHERE email = @email AND password = @password";
        AddParameter(command, "@email", email);
        AddParameter(command, "@password", password);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        long id = Convert.ToInt64(reader["id"]);
        Role role = (Role)Convert.ToInt32(reader["role"]);
        bool isDeleted = Convert.ToBoolean(reader["is_deleted"]);
        return (id, role, isDeleted);
    }
    public long Insert(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO users (name,surname,gender,birthday,phone_number,email,password,role,is_deleted)
            VALUES (@name, @surname,@gender, @birthday,@phoneNumber,@email, @password,@role,@IsDeleted)
            RETURNING id;";
        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@birthday", user.DateOfBirth);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command, "@role", (int)user.Role);
        AddParameter(command,"@isDeleted", user.IsDeleted);
        return Convert.ToInt64(command.ExecuteScalar()); ;
    }
    public int Update(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE users SET name = @name,surname = @surname,gender = @gender,birthday = @birthDay,phone_number = @phoneNumber,email = @email,password = @password,
        role = @role, is_deleted= @isDeleted WHERE id = @id";

        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@birthDay", user.DateOfBirth);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command, "@role", (int)user.Role);
        AddParameter(command, "@id", user.Id);
        AddParameter(command, "@isDeleted", user.IsDeleted);
        return (int)command.ExecuteNonQuery(); ;

    }
    public int Delete(long userId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE users SET is_deleted = true WHERE id = @id";
        AddParameter(command, "@id", userId);
        return command.ExecuteNonQuery(); ;
    }

    public bool EmailExists(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"SELECT EXISTS (SELECT 1 FROM users WHERE email = @email)";
        AddParameter(command, "@email", email);
        return (bool)command.ExecuteScalar()!;
    }

    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    





}
