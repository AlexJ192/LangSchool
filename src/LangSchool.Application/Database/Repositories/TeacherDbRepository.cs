using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class TeacherDbRepository : ITeacherRepository
{
    public Teacher? GetByEmail(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users LEFT JOIN teachers ON users.id = teachers.id WHERE users.email = @email AND users.role = @role";

        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Teacher);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read()) 
            return null;
        
        LanguageLevel languageLevel = Enum.Parse<LanguageLevel>(reader["language_level"].ToString());
        
        return new Teacher(Convert.ToInt32(reader["id"]), reader["name"].ToString(),reader["surname"].ToString(),
            (Gender)Convert.ToInt32(reader["gender"]), Convert.ToDateTime(reader["birthday"]), reader["phone_number"].ToString(),
            reader["email"].ToString(), reader["password"].ToString(), reader["language"].ToString(), languageLevel, Convert.ToDateTime(reader["date_added"]));
    }

    public void Add(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "INSERT INTO users(name, surname, gender, birthday, phone_number, email, password, role) VALUES (@name, @surname, @gender, @birthday, @phone_number, @email, @password, @role) RETURNING id";
        
        AddParameter(userCommand, "@name", teacher.Name);
        AddParameter(userCommand, "@surname", teacher.Surname);
        AddParameter(userCommand, "@gender", (int)teacher.Gender);
        AddParameter(userCommand, "@birthday", teacher.DateOfBirth);
        AddParameter(userCommand,  "@phone_number", teacher.PhoneNumber);
        AddParameter(userCommand, "@email", teacher.EmailAddress);
        AddParameter(userCommand, "@password", teacher.Password);
        AddParameter(userCommand, "@role", (int)teacher.Role);

        long usersId = Convert.ToInt32(userCommand.ExecuteScalar());
        
        IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = "INSERT INTO teachers(id, language, language_level, date_added) VALUES (@id, @language, @language_level, @date_added)";
        
        AddParameter(teacherCommand, "@id", usersId);
        AddParameter(teacherCommand, "@language", teacher.Language);
        AddParameter(teacherCommand, "@language_level", teacher.LanguageLevel.ToString());
        AddParameter(teacherCommand, "@date_added", DateTime.Now);
        
        teacherCommand.ExecuteNonQuery();
    }

    public void Update(Teacher teacher)
    { 
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "UPDATE users SET name = @name, surname = @surname, gender = @gender, birthday = @birthday, phone_number = @phone_number, email = @email, password = @password,  role = @role WHERE id = @id";
        
        AddParameter(userCommand, "@name", teacher.Name);
        AddParameter(userCommand, "@surname", teacher.Surname);
        AddParameter(userCommand, "@gender", (int)teacher.Gender);
        AddParameter(userCommand, "@birthday", teacher.DateOfBirth);
        AddParameter(userCommand,  "@phone_number", teacher.PhoneNumber);
        AddParameter(userCommand, "@email", teacher.EmailAddress);
        AddParameter(userCommand, "@password", teacher.Password);
        AddParameter(userCommand, "@role", (int)teacher.Role);

        userCommand.ExecuteNonQuery();
        
        IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = "UPDATE teachers SET language = @language,  language_level = @language_level WHERE id = @id";
        
        AddParameter(teacherCommand, "@id", teacher.Id);
        AddParameter(teacherCommand, "@language", teacher.Language);
        AddParameter(teacherCommand, "@language_level", teacher.LanguageLevel);

        teacherCommand.ExecuteNonQuery();
    }

    public void Delete(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        
        IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = "DELETE FROM teachers WHERE id = @id";

        AddParameter(teacherCommand, "@id", teacher.Id);
        teacherCommand.ExecuteNonQuery();
        
        IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "DELETE FROM users WHERE id = @id";
        
        AddParameter(userCommand, "@id", teacher.Id);
        userCommand.ExecuteNonQuery();
    }
    
    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}