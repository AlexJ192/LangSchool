using System.Data;
using LangSchool.Application.Domain;


namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository : BaseRepository,IUserRepository
{
    public (long Id, Role Role, bool IsDeleted, bool IsBlocked)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT users.id, users.role, users.is_deleted, students.is_blocked FROM users LEFT JOIN students ON users.id = students.id WHERE users.email = @email AND users.password = @password";
        AddParameter(command, "@email", email);
        AddParameter(command, "@password", password);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        long id = Convert.ToInt64(reader["id"]);
        Role role = (Role)Convert.ToInt32(reader["role"]);
        bool isDeleted = Convert.ToBoolean(reader["is_deleted"]);
        bool isBlocked = false;
        if (reader["is_blocked"] != DBNull.Value)
        {
            isBlocked = Convert.ToBoolean(reader["is_blocked"]);
        }
        
        return (id, role, isDeleted, isBlocked);
    }
    public long Insert(User user)
    {
        using IDbConnection connection = CreateConnection();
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
        return Convert.ToInt64(command.ExecuteScalar()); 
    }
    public int Update(User user)
    {
        using IDbConnection connection = CreateConnection();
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
        return command.ExecuteNonQuery(); 

    }
    public int Delete(long userId)
    {
        using IDbConnection connection = CreateConnection();
        IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE users SET is_deleted = true WHERE id = @id";
        AddParameter(command, "@id", userId);
        return command.ExecuteNonQuery(); 
    }

    public bool EmailExists(string email)
    {
        using IDbConnection connection =CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"SELECT EXISTS (SELECT 1 FROM users WHERE email = @email AND is_deleted=false)";
        AddParameter(command, "@email", email);
        return (bool)command.ExecuteScalar()!;
    }
}
