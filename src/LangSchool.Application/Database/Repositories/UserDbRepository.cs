using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;


namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository :  IUserRepository
{
    public (long Id, Role Role)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();
        
        command.CommandText = "SELECT id, role FROM users WHERE email = @email AND password = @password";
        AddParameter(command, "@email", email);
        AddParameter(command, "@password", password);
        
        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;
        
        long id = Convert.ToInt64(reader["id"]);
        Role role = (Role)Convert.ToInt32(reader["role"]);
        return (id, role);
    }
    public long Insert(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"INSERT INTO users (name,surname,gender,birthday,phone_number,email,password,role)
            VALUES (@name, @surname,@gender, @birthday,@phoneNumber,@email, @password,@role)
            RETURNING id;";
        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@birthday", user.DateOfBirth);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command,"@role", (int)user.Role);
        return Convert.ToInt64(command.ExecuteScalar());;
    }
    public int Update(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"UPDATE users SET name = @name,surname = @surname,gender = @gender,birthday = @birthDay,phone_number = @phoneNumber,email = @email,password = @password,
        role = @role WHERE id = @id";
        
        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@birthDay", user.DateOfBirth);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command, "@role", (int)user.Role);
        AddParameter(command, "@id", user.Id);
        return (int)command.ExecuteNonQuery();;
        
    }
    public int Delete(long userId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"UPDATE users SET role = @deletedRole WHERE id = @id";
        AddParameter(command,"@deletedRole",(int)Role.Deleted);
        AddParameter(command, "@id", userId);
        return command.ExecuteNonQuery();;
    }
    
    public User? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
        IDbCommand command = connection.CreateCommand();
        
        command.CommandText = "SELECT * FROM users WHERE id = @id";
        AddParameter(command, "@id", id);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToUser(reader) : null;
        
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

    private static User MapDbRowToUser(IDataRecord reader)
    {
        // Users loaded generically are mapped to Student as a concrete fallback.
        // For role-specific loading, use StudentDbRepository or TeacherDbRepository.
        throw new InvalidOperationException(
            "Generic user mapping is not supported. Use role-specific repositories.");
    }





}
