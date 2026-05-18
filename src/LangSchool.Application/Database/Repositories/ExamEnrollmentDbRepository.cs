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
        command.CommandText = @"SELECT es.*, COUNT(ee.student_id) as current_enrolled FROM exam_sessions es
        LEFT JOIN exam_enrollments ee ON es.id = ee.exam_id AND ee.status = @acceptedStatus
        WHERE es.language = @language AND es.language_level = @level AND es.exam_datetime > NOW() AND es.status = @scheduledStatus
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
        
        if (IsExamFull(examId)) throw new InvalidOperationException("Nema slobodnih mesta na ispitu.");
        if (IsStudentEnrolledInExam(studentId, examId)) throw new InvalidOperationException("Već ste prijavljeni na ovaj ispit.");
        
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO exam_enrollments (student_id, exam_id, status, enrollment_date) VALUES (@studentId, @examId, @status, @enrollmentDate)";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@status", (int)ExamEnrollmentStatus.Accepted);
        AddParameter(command, "@enrollmentDate", DateTime.Now);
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
}