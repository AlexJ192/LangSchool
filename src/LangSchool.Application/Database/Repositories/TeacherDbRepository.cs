using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class TeacherDbRepository : ITeacherRepository
{
    public Teacher? GetByEmail(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users WHERE email = @email";

        AddParameter(command, "@email", email);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read()) 
            return null;
        
        return new Teacher(Convert.ToInt32(reader["id"]), reader["name"].ToString(),reader["surname"].ToString(),
            (Gender)Convert.ToInt32(reader["gender"]), Convert.ToDateTime(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString());

    }

    public void Add(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO users(name, surname, gender, birthday, phone_number, email, password, role) VALUES (@name, @surname, @gender, @birthday, @phone_number, @email, @password, @role)";
        
        AddParameter(command, "@id", teacher.Id);
        AddParameter(command, "@name", teacher.Name);
        AddParameter(command, "@surname", teacher.Surname);
        AddParameter(command, "@gender", (int)teacher.Gender);
        AddParameter(command, "@birthday", teacher.DateOfBirth);
        AddParameter(command,  "@phone_number", teacher.PhoneNumber);
        AddParameter(command, "@email", teacher.EmailAddress);
        AddParameter(command, "@password", teacher.Password);
        AddParameter(command, "@role", (int)teacher.Role);

        command.ExecuteNonQuery();
    }

    public void Update(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE users SET name = @name, surname = @surname, gender = @gender, birthday = @birthday, phone_number = @phone_number, email = @email, password = @password,  role = @role WHERE id = @id";
        
        AddParameter(command, "@id", teacher.Id);
        AddParameter(command, "@name", teacher.Name);
        AddParameter(command, "@surname", teacher.Surname);
        AddParameter(command, "@gender", (int)teacher.Gender);
        AddParameter(command, "@birthday", teacher.DateOfBirth);
        AddParameter(command,  "@phone_number", teacher.PhoneNumber);
        AddParameter(command, "@email", teacher.EmailAddress);
        AddParameter(command, "@password", teacher.Password);
        AddParameter(command, "@role", (int)teacher.Role);
        
        command.ExecuteNonQuery();
    }

    public void Delete(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM users WHERE id = @id";
        
        AddParameter(command, "@id", teacher.Id);
        command.ExecuteNonQuery();
    }
    
    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}