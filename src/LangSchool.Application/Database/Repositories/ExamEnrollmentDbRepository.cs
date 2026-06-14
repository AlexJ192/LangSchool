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
                                WHERE ee.student_id = @studentId
                                  AND es.language = @language
                                  AND es.language_level >= @level
                                  AND ee.status = @acceptedStatus";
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
                                WHERE es.language = @language
                                  AND es.language_level <= @level
                                  AND es.exam_datetime > NOW()
                                  AND es.status = @scheduledStatus
                                GROUP BY es.id
                                HAVING COUNT(ee.student_id) < es.max_students
                                ORDER BY es.exam_datetime";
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
        command.CommandText = @"INSERT INTO exam_enrollments (student_id, exam_id, status)
                                VALUES (@studentId, @examId, @status)";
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

        using IDbCommand maxCommand = connection.CreateCommand();
        maxCommand.CommandText = "SELECT max_students FROM exam_sessions WHERE id = @examId";
        AddParameter(maxCommand, "@examId", examId);
        int maxStudents = Convert.ToInt32(maxCommand.ExecuteScalar());
        return enrolledCount >= maxStudents;
    }

    public bool CanCancelExamEnrollment(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT es.exam_datetime
                                FROM exam_sessions es
                                JOIN exam_enrollments ee ON es.id = ee.exam_id
                                WHERE ee.student_id = @studentId
                                  AND ee.exam_id = @examId
                                  AND ee.status = @acceptedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@acceptedStatus", (int)ExamEnrollmentStatus.Accepted);

        object? result = command.ExecuteScalar();
        if (result == null || result == DBNull.Value)
        {
            return false;
        }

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
        command.CommandText = @"SELECT student_id, exam_id, status,
                                       reading_exam_points, writing_exam_points,
                                       listening_exam_points, oral_exam_points
                                FROM exam_enrollments
                                WHERE student_id = @studentId";
        AddParameter(command, "@studentId", studentId);

        using IDataReader reader = command.ExecuteReader();
        List<ExamEnrollment> enrollments = new();
        while (reader.Read())
        {
            enrollments.Add(MapExamEnrollment(reader));
        }
        return enrollments;
    }

    public bool HasStudentPassedExam(long studentId, string language, LanguageLevel level)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) FROM exam_enrollments ee JOIN exam_sessions es ON ee.exam_id = es.id
                                WHERE ee.student_id = @studentId
                                  AND es.language = @language
                                  AND es.language_level = @level
                                  AND ee.status = @passedStatus";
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
        command.CommandText = @"SELECT COUNT(*) FROM exam_enrollments
                                WHERE student_id = @studentId
                                  AND exam_id = @examId
                                  AND status = @failedStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        AddParameter(command, "@failedStatus", (int)ExamEnrollmentStatus.Failed);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public int GetGradeForExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT reading_exam_points, writing_exam_points, listening_exam_points, oral_exam_points
                                FROM exam_enrollments
                                WHERE student_id = @studentId
                                  AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);

        using IDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return 0;
        }

        int reading = reader["reading_exam_points"] is DBNull ? 0 : Convert.ToInt32(reader["reading_exam_points"]);
        int writing = reader["writing_exam_points"] is DBNull ? 0 : Convert.ToInt32(reader["writing_exam_points"]);
        int listening = reader["listening_exam_points"] is DBNull ? 0 : Convert.ToInt32(reader["listening_exam_points"]);
        int oral = reader["oral_exam_points"] is DBNull ? 0 : Convert.ToInt32(reader["oral_exam_points"]);
        return reading + writing + listening + oral;
    }

    public void DeleteStudentExamEnrollments(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM exam_enrollments WHERE student_id = @studentId";
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }

    public List<Student> GetStudentsEnrolledInExam(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT users.*, students.education_level, students.penalty_points, students.is_blocked
                                FROM users
                                INNER JOIN students ON users.id = students.id
                                INNER JOIN exam_enrollments ON users.id = exam_enrollments.student_id
                                WHERE exam_enrollments.exam_id = @examId
                                  AND users.is_deleted = false";
        AddParameter(command, "@examId", examId);

        using IDataReader reader = command.ExecuteReader();
        List<Student> enrolledStudents = new();
        while (reader.Read())
        {
            enrolledStudents.Add(StudentDbRepository.MapDbRowToStudent(reader));
        }
        return enrolledStudents;
    }

    public List<ExamEnrollment> GetExamEnrollments(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT ee.student_id, ee.exam_id, ee.status,
                                       ee.reading_exam_points, ee.writing_exam_points,
                                       ee.listening_exam_points, ee.oral_exam_points
                                FROM exam_enrollments ee
                                INNER JOIN users u ON u.id = ee.student_id
                                WHERE ee.exam_id = @examId
                                  AND u.is_deleted = false";
        AddParameter(command, "@examId", examId);

        using IDataReader reader = command.ExecuteReader();
        List<ExamEnrollment> enrollments = new();
        while (reader.Read())
        {
            enrollments.Add(MapExamEnrollment(reader));
        }

        return enrollments;
    }

    public void UpdateExamEnrollment(ExamEnrollment enrollment)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"UPDATE exam_enrollments
                            SET status = @status,
                                reading_exam_points = @readingExamPoints,
                                writing_exam_points = @writingExamPoints,
                                listening_exam_points = @listeningExamPoints,
                                oral_exam_points = @oralExamPoints
                            WHERE student_id = @studentId
                              AND exam_id = @examId";

        AddParameter(command, "@status", (int)enrollment.Status);
        AddParameter(command, "@studentId", enrollment.StudentId);
        AddParameter(command, "@examId", enrollment.ExamId);

        object reading = enrollment.Grade != null ? enrollment.Grade.ReadingExamPoints : DBNull.Value;
        object writing = enrollment.Grade != null ? enrollment.Grade.WritingExamPoints : DBNull.Value;
        object listening = enrollment.Grade != null ? enrollment.Grade.ListeningExamPoints : DBNull.Value;
        object oral = enrollment.Grade != null ? enrollment.Grade.OralExamPoints : DBNull.Value;

        AddParameter(command, "@readingExamPoints", reading);
        AddParameter(command, "@writingExamPoints", writing);
        AddParameter(command, "@listeningExamPoints", listening);
        AddParameter(command, "@oralExamPoints", oral);

        command.ExecuteNonQuery();
    }

    public List<ExamEnrollment> GetExamEnrollmentsForExams(List<long> examIds)
    {
        if (examIds == null || examIds.Count == 0)
        {
            return new List<ExamEnrollment>();
        }

        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        string examIdsParam = string.Join(",", examIds);
        command.CommandText = $@"SELECT ee.student_id, ee.exam_id, ee.status,
                                       ee.reading_exam_points, ee.writing_exam_points,
                                       ee.listening_exam_points, ee.oral_exam_points
                                FROM exam_enrollments ee
                                INNER JOIN users u ON u.id = ee.student_id
                                WHERE ee.exam_id IN ({examIdsParam})
                                  AND u.is_deleted = false";

        using IDataReader reader = command.ExecuteReader();
        List<ExamEnrollment> enrollments = new();
        while (reader.Read())
        {
            enrollments.Add(MapExamEnrollment(reader));
        }

        return enrollments;
    }

    private static ExamEnrollment MapExamEnrollment(IDataRecord reader)
    {
        long studentId = Convert.ToInt64(reader["student_id"]);
        long examId = Convert.ToInt64(reader["exam_id"]);
        var status = (ExamEnrollmentStatus)Convert.ToInt32(reader["status"]);

        ExamEnrollmentGrade? grade = null;
        if (reader["reading_exam_points"] is not DBNull)
        {
            grade = new ExamEnrollmentGrade(
                            studentId: studentId,
                            readingExamPoints: Convert.ToInt32(reader["reading_exam_points"]),
                            writingExamPoints: Convert.ToInt32(reader["writing_exam_points"]),
                            listeningExamPoints: Convert.ToInt32(reader["listening_exam_points"]),
                            oralExamPoints: Convert.ToInt32(reader["oral_exam_points"])
                        );
        }

        return new ExamEnrollment(
            studentId: studentId,
            examId: examId,
            status: status,
            grade: grade
        );
    }
}
