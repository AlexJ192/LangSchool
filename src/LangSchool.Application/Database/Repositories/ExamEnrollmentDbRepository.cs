using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ExamEnrollmentDbRepository : BaseRepository, IExamEnrollmentRepository
{
    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    
    public bool HasStudentPassedLanguageLevel(long studentId, string language, LanguageLevel level)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) FROM exam_enrollments ee JOIN exam_sessions es ON ee.exam_id = es.id
        WHERE ee.student_id = @studentId AND es.language = @language AND es.language_level >= @level AND ee.status = @acceptedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@language", language);
        AddParameter(command, "@level", level.ToString());
        AddParameter(command, "@acceptedStatus", (int)ExamEnrollmentStatus.Accepted);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    
    public int GetEnrolledCountForExam(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE exam_id = @examId AND status = @status";
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@status", (int)ExamEnrollmentStatus.Accepted);
        return Convert.ToInt32(command.ExecuteScalar());
    }
    
    public List<ExamSession> GetAvailableExamsByLanguageAndLevel(string language, string level)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT es.* FROM exam_sessions es
        LEFT JOIN exam_enrollments ee ON es.id = ee.exam_id AND ee.status = @acceptedStatus
        WHERE es.language = @language AND es.language_level <= @level AND es.exam_datetime > NOW() AND es.status = @scheduledStatus
        GROUP BY es.id HAVING COUNT(ee.student_id) < es.max_students ORDER BY es.exam_datetime";
        AddParameter(command, "@language", language);
        AddParameter(command, "@level", level);
        AddParameter(command, "@acceptedStatus", (int)ExamEnrollmentStatus.Accepted);
        AddParameter(command, "@scheduledStatus", (int)ExamSessionStatus.Scheduled);

        var sessions = new List<ExamSession>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            sessions.Add(ExamSessionDbRepository.MapExamSession(reader));
        }
        return sessions;
    }
    
    public void EnrollStudentToExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO exam_enrollments (student_id, exam_id, status) VALUES (@studentId, @examId, @status)";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@status", (int)ExamEnrollmentStatus.Accepted);
        command.ExecuteNonQuery();
    }
    
    public bool IsExamFull(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) FROM exam_enrollments WHERE exam_id = @examId AND status = @status";
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@status", (int)ExamEnrollmentStatus.Accepted);
        int enrolledCount = Convert.ToInt32(command.ExecuteScalar());
        
        command.CommandText = "SELECT max_students FROM exam_sessions WHERE id = @examId";
        AddParameter(command, "@examId", examId);
        int maxStudents = Convert.ToInt32(command.ExecuteScalar());
        return enrolledCount >= maxStudents;
    }
    
    public bool CanCancelExamEnrollment(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText =
            @"SELECT es.exam_datetime FROM exam_sessions es JOIN exam_enrollments ee ON es.id = ee.exam_id
            WHERE ee.student_id = @studentId AND ee.exam_id = @examId and ee.status = @acceptedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@acceptedStatus", (int)ExamEnrollmentStatus.Accepted);
        
        object? result = command.ExecuteScalar();
        if (result == null || result == DBNull.Value)
            return false;
        DateTime examDateTime = Convert.ToDateTime(result);
        return examDateTime.AddDays(-2) > DateTime.Now;
    }
    
    public void CancelExamEnrollment(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        command.ExecuteNonQuery();
    }
    
    public List<ExamEnrollment> GetExamEnrollmentsForStudent(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT student_id, exam_id, status FROM exam_enrollments WHERE student_id = @studentId";
        AddParameter(command, "@studentId", studentId);

        using IDataReader reader = command.ExecuteReader();
        List<ExamEnrollment> enrollments = new();
        while (reader.Read())
        {
            enrollments.Add(new ExamEnrollment(
                studentId: Convert.ToInt64(reader["student_id"]),
                examId: Convert.ToInt64(reader["exam_id"]),
                status: (ExamEnrollmentStatus)Convert.ToInt32(reader["status"])));
        }
        return enrollments;
    }
    
    public bool HasStudentPassedExam(long studentId, string language, LanguageLevel level)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) FROM exam_enrollments ee JOIN exam_sessions es ON ee.exam_id = es.id
        WHERE ee.student_id = @studentId AND es.language = @language AND es.language_level = @level AND ee.status = @passedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@language", language);
        AddParameter(command, "@level", level.ToString());
        AddParameter(command, "@passedStatus", (int)ExamEnrollmentStatus.Passed);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    
    public bool HasStudentFailedThisExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId AND status = @failedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@failedStatus", (int)ExamEnrollmentStatus.Failed);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    
    public int GetGradeForExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT grade FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        object? result = command.ExecuteScalar();
        return result != null ? Convert.ToInt32(result) : 0;
    }
    
    public void DeleteStudentExamEnrollments(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM exam_enrollments WHERE student_id = @studentId";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
}