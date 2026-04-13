using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;

namespace LangSchool.Application.Database.Repositories;

public class StudentDbRepository : Subject
{
    public StudentDbRepository() {}
    
    public Student Create(Student student)
    {
        UserDbRepository userRepo = new UserDbRepository();
        User createdUser = userRepo.Create(student.User);
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO students (id, education_level, penalty_points, is_blocked)
            VALUES (@id, @educationLevel, @penaltyPoints, @isBlocked)";
        
        IDbDataParameter idParam = command.CreateParameter();
        idParam.ParameterName = "@id";
        idParam.Value = createdUser.Id;
        command.Parameters.Add(idParam);

        IDbDataParameter educationParam = command.CreateParameter();
        educationParam.ParameterName = "@educationLevel";
        educationParam.Value = student.EducationLevel;
        command.Parameters.Add(educationParam);

        IDbDataParameter penaltyParam = command.CreateParameter();
        penaltyParam.ParameterName = "@penaltyPoints";
        penaltyParam.Value = student.PenaltyPoints;
        command.Parameters.Add(penaltyParam);

        IDbDataParameter blockingParam = command.CreateParameter();
        blockingParam.ParameterName = "@isBlocked";
        blockingParam.Value = student.IsBlocked;
        command.Parameters.Add(blockingParam);

        Student createdStudent = new Student(createdUser.Id, student.EducationLevel, student.PenaltyPoints, student.IsBlocked, createdUser);

        NotifyObservers();

        return createdStudent;
    }
}