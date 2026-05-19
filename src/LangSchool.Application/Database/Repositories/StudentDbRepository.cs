using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;

namespace LangSchool.Application.Database.Repositories;

public class StudentDbRepository : BaseRepository,IStudentRepository
{
    private readonly UserDbRepository _userRepository = new();
    public long Insert(Student student)
    {
        long userId = _userRepository.Insert(student);
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO students (id, education_level, penalty_points, is_blocked) VALUES (@id, @educationLevel, @penaltyPoints, @isBlocked)";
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
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE students SET education_level = @educationLevel, penalty_points = @penaltyPoints, is_blocked = @isBlocked WHERE id = @id";
        AddParameter(command, "@educationLevel", (int)student.EducationLevel);
        AddParameter(command, "@penaltyPoints", student.PenaltyPoints);
        AddParameter(command, "@isBlocked", student.IsBlocked);
        AddParameter(command, "@id", student.Id);
        return command.ExecuteNonQuery() + userRowsAffected;
    }
    public int Delete(long studentId)=> _userRepository.Delete(studentId);
    
    public Student? GetById(long id)
    {
        using IDbConnection connection = CreateConnection(); ;
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.id = @id";
        AddParameter(command, "@id", id);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToStudent(reader) : null;
    }

    public Student? GetByEmail(string email)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.email = @email AND users.role = @role AND users.is_deleted=false";
        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Student);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToStudent(reader) : null;
    }
    
    public List<Student> GetAll()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.role = @role";
        AddParameter(command, "@role", (int)Role.Student);

        var students = new List<Student>();

        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
            students.Add(MapDbRowToStudent(reader));
        return students;
    }
    
    public bool HasThreeOrMorePenaltyPoints(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT penalty_points FROM students WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        return Convert.ToInt32(command.ExecuteScalar()) >= 3;
    }
    
    public bool IsStudentBlocked(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT is_blocked FROM students WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        return Convert.ToBoolean(command.ExecuteScalar());
    }

    public void BlockStudent(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET is_blocked = true WHERE id = @studentId";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }

    public void UnblockStudent(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET is_blocked = false, penalty_points = penalty_points - 1 WHERE id = @studentId AND penalty_points > 0";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }

    public void ReducePenaltyPointsMonthly()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET penalty_points = penalty_points - 1 WHERE is_blocked = false AND penalty_points > 0";
        command.ExecuteNonQuery();
    }
    
    private static Student MapDbRowToStudent(IDataRecord reader)
    {
        return new Student(
            id: Convert.ToInt64(reader["id"]),
            name: reader["name"].ToString()!,
            surname: reader["surname"].ToString()!,
            gender: (Gender)Convert.ToInt32(reader["gender"]),
            dateOfBirth: ConvertToDate(reader["birthday"]),
            phoneNumber: reader["phone_number"].ToString()!,
            emailAddress: reader["email"].ToString()!,
            password: reader["password"].ToString()!,
            educationLevel: (EducationLevel)Convert.ToInt32(reader["education_level"]),
            penaltyPoints: Convert.ToInt32(reader["penalty_points"]),
            isBlocked: Convert.ToBoolean(reader["is_blocked"]),
            isDeleted: Convert.ToBoolean(reader["is_deleted"]));
    }

    public void IncrementPenaltyPoints(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE students SET penalty_points = penalty_points + 1" 
                              + " WHERE id = @studentId;";

        AddParameter(command, "@studentId", studentId);
        
        command.ExecuteNonQuery();
    }
}
