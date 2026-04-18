using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;

namespace LangSchool.Application.Database.Repositories;

public class StudentDbRepository :  IStudentRepository
{
    private readonly UserDbRepository _userRepository=new();
    public long Insert(Student student)
    {
        long userId = _userRepository.Insert(student); 
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"
            INSERT INTO students (id, education_level, penalty_points, is_blocked)
            VALUES (@id, @educationLevel, @penaltyPoints, @isBlocked)";
        AddParameter(command, "@id", userId);
        AddParameter(command, "@educationLevel", (int)student.EducationLevel);
        AddParameter(command, "@penaltyPoints", student.PenaltyPoints);
        AddParameter(command, "@isBlocked", student.IsBlocked);
        command.ExecuteNonQuery();
        return userId;
    }
    
    public int Update(Student student)
    {
        int userRowsAffected = _userRepository.Update(student);
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE students
            SET education_level = @educationLevel,
                penalty_points = @penaltyPoints,
                is_blocked = @isBlocked
            WHERE id = @id";
        AddParameter(command, "@educationLevel", (int)student.EducationLevel);
        AddParameter(command, "@penaltyPoints", student.PenaltyPoints);
        AddParameter(command, "@isBlocked", student.IsBlocked);
        AddParameter(command, "@id", student.Id);
        return command.ExecuteNonQuery() + userRowsAffected;
    }
    public void Delete(long studentId)
    {
        _userRepository.Delete(studentId);

    }

    public Student? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.id = @id";
        AddParameter(command, "@id", id);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToStudent(reader) : null;
    }
    
    public Student? GetByEmail(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.email = @email AND users.role = @role";
        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Student);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToStudent(reader) : null;
    }
    
    public List<Student> GetAllStudents()
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.role = @role;";
        AddParameter(command, "@role", (int)Role.Student);
        var students = new List<Student>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
            students.Add(MapDbRowToStudent(reader));
        return students;
    }
    public bool HasActiveCourseOrExam(long studentId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS ( SELECT 1 FROM course_enrollments ce JOIN courses c ON ce.course_id = c.id  WHERE ce.student_id = @id AND c.status IN (0, 1) OR EXISTS ( SELECT 1 FROM exam_enrollments ee JOIN exam_sessions es ON ee.exam_id = es.id  WHERE ee.student_id = @id AND es.status = 1))";
        AddParameter(command, "@id", studentId);
        return (bool)command.ExecuteScalar()!;
    }
    
    private static Student MapDbRowToStudent(IDataRecord reader)
    {
        return new Student(
            id: Convert.ToInt64(reader["id"]), 
            name: reader["name"].ToString()!, 
            surname: reader["surname"].ToString()!, 
            gender: (Gender)Convert.ToInt32(reader["gender"]),
            dateOfBirth: ConvertToDateTime(reader["birthday"]), 
            phoneNumber: reader["phone_number"].ToString()!, 
            emailAddress: reader["email"].ToString()!, 
            password: reader["password"].ToString()!,
            educationLevel:(EducationLevel)Convert.ToInt32(reader["education_level"]), 
            penaltyPoints: Convert.ToInt32(reader["penalty_points"]), 
            isBlocked:Convert.ToBoolean(reader["is_blocked"]));
    }
    private static DateTime ConvertToDateTime(object value)
    {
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