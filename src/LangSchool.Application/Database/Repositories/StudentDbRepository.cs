using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;

namespace LangSchool.Application.Database.Repositories;

public class StudentDbRepository : Subject, IStudentRepository
{
    public StudentDbRepository() {}
    
    private static Student MapDbRowToStudent(IDataRecord reader)
    {
        EducationLevel educationLevel = (EducationLevel)Convert.ToInt32(reader["education_level"]);
        return new Student(Convert.ToInt64(reader["id"]), reader["name"].ToString(), reader["surname"].ToString(), (Gender)Convert.ToInt32(reader["gender"]),
            ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString(),
            educationLevel, Convert.ToInt32(reader["penalty_points"]), Convert.ToBoolean(reader["is_blocked"]));
    }
    private static DateTime ConvertToDateTime(object value)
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
    
    public int Delete(long userId)
    {
        UserDbRepository userRepository = new UserDbRepository();
        int userRowsAffected = userRepository.Delete(userId);
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
        DELETE FROM students
        WHERE id = @userId;";
        
        AddParameter(command, "@userId", userId);
            
        int rowsAffected = command.ExecuteNonQuery();
        return rowsAffected + userRowsAffected;
    }
    
    public int Update(Student student)
    {
        if (student == null)
        {
            throw new ArgumentNullException(nameof(student), "Value cannot be null");
        }
        
        UserDbRepository userRepository = new UserDbRepository();
        int userRowsAffected = userRepository.Update(student);
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE students
            SET education_level = @educationLevel,
                penalty_points = @penaltyPoints,
                is_blocked = @isBlocked
            WHERE id = @userId;";
        
        AddParameter(command, "@educationLevel", (int)student.EducationLevel);
        AddParameter(command, "@penaltyPoints", student.PenaltyPoints);
        AddParameter(command, "@isBlocked", student.IsBlocked);
        AddParameter(command, "@userId", student.Id);

        int rowsAffected = (int)command.ExecuteNonQuery();
        return rowsAffected + userRowsAffected;
        
        /*Student updatedStudent = new Student(student.Id, student.EducationLevel, student.PenaltyPoints, student.IsBlocked ,student.User);
        NotifyObservers();

        return updatedStudent;*/
    }
    public Student? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
        
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.id = @userId;";
        AddParameter(command, "@userId", id);

        IDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;
        
        Student student = MapDbRowToStudent(reader);
        return student;
    }
    
    public long Insert(Student student)
    {
        UserDbRepository userRepository = new UserDbRepository();
        long userId = userRepository.Insert(student);
        
        UserDbRepository userRepo = new UserDbRepository();
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO students (id, education_level, penalty_points, is_blocked)
            VALUES (@id, @educationLevel, @penaltyPoints, @isBlocked);";
        
        AddParameter(command, "@id", userId);
        AddParameter(command, "@educationLevel", (int)student.EducationLevel);
        AddParameter(command, "@penaltyPoints", student.PenaltyPoints);
        AddParameter(command, "@isBlocked", student.IsBlocked);
        
        command.ExecuteNonQuery();
        
        NotifyObservers();

        return userId;
    }
    public Student? GetByEmail(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, teachers.language, teachers.language_level, teachers.date_added FROM users INNER JOIN teachers ON users.id = teachers.id WHERE users.email = @email AND users.role = @role;";

        AddParameter(command, "@email", email);
        AddParameter(command, "@role", (int)Role.Teacher);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return MapDbRowToStudent(reader);
    }
    
    public bool HasActiveCourse(Student student)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM courses INNER JOIN course_enrollments ce ON courses.id = ce.course_id WHERE ce.student_id = @id AND courses.status IN (0, 1);";
        AddParameter(command, "@id", student.Id);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool HasExamCourse(Student student)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM exam_enrollments ee JOIN exam_sessions es ON ee.exam_id = es.id WHERE ee.student_id = @studentId  AND es.status = 1;";
        AddParameter(command, "@studentId", student.Id);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public List<Student> GetAllStudents()
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users INNER JOIN students ON users.id = students.id WHERE users.role = @role;";
        AddParameter(command, "@role", (int)Role.Student);

        List<Student> students = new List<Student>();

        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            Student student = MapDbRowToStudent(reader);
            students.Add(student);
        }
        return students;
    }
}