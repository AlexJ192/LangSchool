using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class TeacherDbRepository : ITeacherRepository
{
    public Teacher? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.id = @id AND users.role = @role";

        AddParameter(command, "@id", id);
        AddParameter(command, "@role", (int)Role.Teacher);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read()) 
            return null;
        
        LanguageLevel languageLevel = Enum.Parse<LanguageLevel>(reader["language_level"].ToString());
        
        return new Teacher(Convert.ToInt32(reader["id"]), reader["name"].ToString(),reader["surname"].ToString(),
            (Gender)Convert.ToInt32(reader["gender"]), ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(),
            reader["email"].ToString(), reader["password"].ToString(), reader["language"].ToString(), languageLevel, ConvertToDateTime(reader["date_added"]));
    }
    public Teacher? GetByEmail(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.email = @email AND users.role = @role";

        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Teacher);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read()) 
            return null;
        
        LanguageLevel languageLevel = Enum.Parse<LanguageLevel>(reader["language_level"].ToString());
        
        return new Teacher(Convert.ToInt32(reader["id"]), reader["name"].ToString(),reader["surname"].ToString(),
            (Gender)Convert.ToInt32(reader["gender"]), ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(),
            reader["email"].ToString(), reader["password"].ToString(), reader["language"].ToString(), languageLevel, ConvertToDateTime(reader["date_added"]));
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
        
        AddParameter(userCommand, "@id", teacher.Id);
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
        AddParameter(teacherCommand, "@language_level", teacher.LanguageLevel.ToString());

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
    
    public List<Teacher> GetAllTeachers()
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
    
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.role = @role";
        AddParameter(command, "@role", (int)Role.Teacher);

        List<Teacher> teachers = new List<Teacher>();
    
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            LanguageLevel languageLevel = Enum.Parse<LanguageLevel>(reader["language_level"].ToString());
        
            Teacher teacher = new Teacher(Convert.ToInt64(reader["id"]), reader["name"].ToString(), reader["surname"].ToString(), (Gender)Convert.ToInt32(reader["gender"]), 
                ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString(), 
                reader["language"].ToString(), languageLevel, ConvertToDateTime(reader["date_added"]));
            teachers.Add(teacher);
        }
        return teachers;
    }

    public bool HasActiveCourse(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM teachers INNER JOIN courses ON teachers.id = courses.teacher_id WHERE teachers.id = @id AND start_date > CURRENT_DATE";
        AddParameter(command, "@id", teacher.Id);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool HasExamCourse(Teacher teacher)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM teachers INNER JOIN exam_sessions ON teachers.id = exam_sessions.teacher_id WHERE teachers.id = @id AND exam_datetime > NOW()";
        AddParameter(command, "@id", teacher.Id);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private DateTime ConvertToDateTime(object value)
    {
        if (value == null || value == DBNull.Value)
            return DateTime.MinValue;
    
        if (value is DateOnly dateOnly)
            return dateOnly.ToDateTime(TimeOnly.MinValue);
    
        if (value is DateTime dateTime)
            return dateTime;
    
        return Convert.ToDateTime(value);
    }
    
    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}