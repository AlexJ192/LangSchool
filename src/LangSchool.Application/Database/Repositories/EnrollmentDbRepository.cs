using System.Data;

namespace LangSchool.Application.Database.Repositories;

public class EnrollmentDbRepository:BaseRepository,IEnrollmentRepository
{
    public bool IsStudentEnrolledInCourse(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@courseId",courseId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@examId",examId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
        
    }
}