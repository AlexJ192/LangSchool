using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class TeacherDbRepository : BaseRepository, ITeacherRepository
{
    public Teacher? GetById(long id)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.id = @id AND users.role = @role";
        AddParameter(command, "@id", id);
        AddParameter(command, "@role", (int)Role.Teacher);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToTeacher(reader) : null;
    }
    public Teacher? GetByEmail(string email)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.email = @email AND users.role = @role AND users.is_deleted=false";
        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Teacher);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToTeacher(reader) : null;
    }

    public long Insert(Teacher teacher)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "INSERT INTO users(name, surname, gender, birthday, phone_number, email, password, role,is_deleted) VALUES (@name, @surname, @gender, @birthday, @phoneNumber, @email, @password, @role,@isDeleted) RETURNING id";
        AddParameter(userCommand, "@name", teacher.Name);
        AddParameter(userCommand, "@surname", teacher.Surname);
        AddParameter(userCommand, "@gender", (int)teacher.Gender);
        AddParameter(userCommand, "@birthday", teacher.DateOfBirth);
        AddParameter(userCommand, "@phoneNumber", teacher.PhoneNumber);
        AddParameter(userCommand, "@email", teacher.EmailAddress);
        AddParameter(userCommand, "@password", teacher.Password);
        AddParameter(userCommand, "@role", (int)teacher.Role);
        AddParameter(userCommand,"@isDeleted", teacher.IsDeleted);
        long usersId = Convert.ToInt64(userCommand.ExecuteScalar());
        using IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = "INSERT INTO teachers(id, language, language_level, date_added) VALUES (@id, @language, @languageLevel, @date_added)";
        AddParameter(teacherCommand, "@id", usersId);
        AddParameter(teacherCommand, "@language", teacher.Language);
        AddParameter(teacherCommand, "@languageLevel", teacher.LanguageLevel);
        AddParameter(teacherCommand, "@date_added", DateTime.Now);
        teacherCommand.ExecuteNonQuery();
        return usersId;
    }

    private readonly UserDbRepository _userDbRepository=new();
    
    public int Update(Teacher teacher)
    {
        int rowsAffected = 0;
        rowsAffected+=_userDbRepository.Update(teacher);
        using IDbConnection connection = CreateConnection();
        IDbCommand teacherCommand = connection.CreateCommand();
        
        teacherCommand.CommandText = "UPDATE teachers SET language = @language,  language_level = @language_level WHERE id = @id";

        AddParameter(teacherCommand, "@id", teacher.Id);
        AddParameter(teacherCommand, "@language", teacher.Language);
        AddParameter(teacherCommand, "@language_level", teacher.LanguageLevel);
        rowsAffected+= teacherCommand.ExecuteNonQuery();
        return rowsAffected;
    }

    public int Delete(Teacher teacher)
    {
        int rowsAffected = 0;
        using IDbConnection connection = CreateConnection();
        
        using IDbCommand updateDirectorCoursesCommand = connection.CreateCommand();
        updateDirectorCoursesCommand.CommandText = @"UPDATE courses SET teacher_id = NULL WHERE teacher_id = @teacherId AND director_created = TRUE";
        AddParameter(updateDirectorCoursesCommand, "@teacherId", teacher.Id);
        rowsAffected += updateDirectorCoursesCommand.ExecuteNonQuery();
        
        using IDbCommand deleteRegularCoursesCommand = connection.CreateCommand();
        deleteRegularCoursesCommand.CommandText = @"DELETE FROM courses WHERE teacher_id = @teacherId AND director_created = FALSE";
        AddParameter(deleteRegularCoursesCommand, "@teacherId", teacher.Id);
        rowsAffected += deleteRegularCoursesCommand.ExecuteNonQuery();
        
        using IDbCommand deleteExamsCommand = connection.CreateCommand();
        deleteExamsCommand.CommandText = "DELETE FROM exam_sessions WHERE teacher_id = @teacherId";
        AddParameter(deleteExamsCommand, "@teacherId", teacher.Id);
        rowsAffected += deleteExamsCommand.ExecuteNonQuery();
        
        using IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = "DELETE FROM teachers WHERE id = @id";
        AddParameter(teacherCommand, "@id", teacher.Id);
        rowsAffected += teacherCommand.ExecuteNonQuery();

        using IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "UPDATE users SET is_deleted = true WHERE id = @id";
        AddParameter(userCommand, "@id", teacher.Id);
        rowsAffected += userCommand.ExecuteNonQuery();
        
        return rowsAffected;
    }

    public List<Teacher> GetAllTeachers()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.role = @role";
        AddParameter(command, "@role", (int)Role.Teacher);

        var teachers = new List<Teacher>();

        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
            teachers.Add(MapDbRowToTeacher(reader));
        return teachers;
    }
    
    public void Reactivate(Teacher teacher)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand teacherCommand = connection.CreateCommand();
        teacherCommand.CommandText = @"
        INSERT INTO teachers(id, language, language_level, date_added) 
        VALUES (@id, @language, @languageLevel, @date_added)";
        AddParameter(teacherCommand, "@id", teacher.Id);
        AddParameter(teacherCommand, "@language", teacher.Language);
        AddParameter(teacherCommand, "@languageLevel", teacher.LanguageLevel);
        AddParameter(teacherCommand, "@date_added", DateTime.Now);
        teacherCommand.ExecuteNonQuery();
        using IDbCommand userCommand = connection.CreateCommand();
        userCommand.CommandText = "UPDATE users SET is_deleted = false WHERE id = @id";
        AddParameter(userCommand, "@id", teacher.Id);
        userCommand.ExecuteNonQuery();
    }

    private static Teacher MapDbRowToTeacher(IDataRecord reader)
    {
        return new Teacher(Convert.ToInt64(reader["id"]), reader["name"].ToString(), reader["surname"].ToString(), (Gender)Convert.ToInt32(reader["gender"]),
            ConvertToDate(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString(),
            reader["language"].ToString(), reader["language_level"].ToString(), ConvertToDate(reader["date_added"]));
    }
}
