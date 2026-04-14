using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;

namespace LangSchool.Application.Database.Repositories;

public class StudentDbRepository : Subject
{
    public StudentDbRepository() {}

    public int Delete(long userId)
    {
        UserDbRepository userRepository = new UserDbRepository();
        int userRowsAffected = userRepository.Delete(userId);
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
        DELETE FROM students
        WHERE id = @userId";
        
        IDbDataParameter idParam = CreateDataParameter(command, "@userId", userId);
            
        command.Parameters.Add(idParam);
            
        int rowsAffected = command.ExecuteNonQuery();
        return rowsAffected + userRowsAffected;
    }
    
    public int Update(Student student)
    {
        if (student == null)
        {
            throw new ArgumentNullException(nameof(student), "Value cannot be null");
        }
        if (student.User == null)
        {
            throw new ArgumentNullException(nameof(student), "Value cannot be null");
        }
        
        UserDbRepository userRepository = new UserDbRepository();
        int userRowsAffected = userRepository.Update(student.User);
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE students
            SET education_level = @educationLevel,
                penalty_points = @penaltyPoints,
                is_blocked = @isBlocked
            WHERE id = @userId";
        
        IDbDataParameter educationParam = CreateDataParameter(command, "@educationLevel", student.EducationLevel);
        IDbDataParameter penaltyParam = CreateDataParameter(command, "@penaltyPoints", student.PenaltyPoints);
        IDbDataParameter blockingParam = CreateDataParameter(command, "@isBlocked", student.IsBlocked);
        IDbDataParameter idParam = CreateDataParameter(command, "@userId", student.Id);

        command.Parameters.Add(educationParam);
        command.Parameters.Add(penaltyParam);
        command.Parameters.Add(blockingParam);
        command.Parameters.Add(idParam);
        
        int rowsAffected = command.ExecuteNonQuery();
        return rowsAffected + userRowsAffected;
        
        /*Student updatedStudent = new Student(student.Id, student.EducationLevel, student.PenaltyPoints, student.IsBlocked ,student.User);
        NotifyObservers();

        return updatedStudent;*/
    }
    public Student? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
            
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM students WHERE id = @userId";
        command.Parameters.Add(CreateDataParameter(command, "@userId", id));

        IDataReader reader = command.ExecuteReader();
        
        Student student = null;
        
        while (reader.Read())
        {
            // Kreiramo User objekat samo jednom (prvi red)
            if (student == null)
            {
                Console.WriteLine("uso sam u if");
                // Indeksi kolona odgovaraju redosledu u SELECT listi (0-based)
                long userId = reader.GetInt64(0);
                string educationLevel = reader.GetString(1);
                int penaltyPoints = reader.GetInt32(2);
                bool isBlocked = reader.GetBoolean(3);

                UserDbRepository userRepository = new UserDbRepository();
                User user = null;
                
                try
                {
                    user = userRepository.GetById(userId);
                    student = new Student(userId, educationLevel, penaltyPoints, isBlocked, user);
                    return student;
                }
                catch(NullReferenceException ex)
                {
                    Console.WriteLine($"Null reference: {ex.Message}");
                }
                catch(ArgumentNullException ex)
                {
                    Console.WriteLine($"Null argument: {ex.ParamName}");
                }
            }
        }

        return null;
    }
    private IDbDataParameter CreateDataParameter(IDbCommand command, string parameterName, object value)
    {
        IDbDataParameter param = command.CreateParameter();
        param.ParameterName = parameterName;
        param.Value = value;
        return param;
    }
    
    public Student Create(Student student)
    {
        UserDbRepository userRepo = new UserDbRepository();
        User createdUser = userRepo.CreateStudentUser(student.User);
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO students (id, education_level, penalty_points, is_blocked)
            VALUES (@id, @educationLevel, @penaltyPoints, @isBlocked)";
        
        IDbDataParameter idParam = CreateDataParameter(command, "@id", createdUser.Id);
        IDbDataParameter educationParam = CreateDataParameter(command, "@educationLevle", student.EducationLevel);
        IDbDataParameter penaltyParam = CreateDataParameter(command, "@penaltyPoints", student.PenaltyPoints);
        IDbDataParameter blockingParam = CreateDataParameter(command, "@isBlocked", student.IsBlocked);

        command.Parameters.Add(idParam);
        command.Parameters.Add(educationParam);
        command.Parameters.Add(penaltyParam);
        command.Parameters.Add(blockingParam);
        
        Student createdStudent = new Student(createdUser.Id, student.EducationLevel, student.PenaltyPoints, student.IsBlocked, createdUser);

        NotifyObservers();

        return createdStudent;
    }
}