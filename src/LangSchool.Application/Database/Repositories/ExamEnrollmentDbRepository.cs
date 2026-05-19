using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ExamEnrollmentDbRepository : BaseRepository, IExamEnrollmentRepository
{
    public bool IsStudentEnrolledInCourse(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public List<Student> GetStudentsEnrolledInExam(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT users.*, students.education_level, students.penalty_points, students.is_blocked FROM users 
                                INNER JOIN students ON users.id = students.id 
                                INNER JOIN exam_enrollments ON users.id = exam_enrollments.student_id 
                                WHERE exam_enrollments.exam_id = @examId AND users.is_deleted=false";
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
            enrollments.Add(new ExamEnrollment(
                studentId: Convert.ToInt64(reader["student_id"]),
                examId: Convert.ToInt64(reader["exam_id"]),
                status: (ExamEnrollmentStatus)Convert.ToInt32(reader["status"]),
                readingExamPoints: reader["reading_exam_points"] is DBNull ? null : Convert.ToInt32(reader["reading_exam_points"]),
                writingExamPoints: reader["writing_exam_points"] is DBNull ? null : Convert.ToInt32(reader["writing_exam_points"]),
                listeningExamPoints: reader["listening_exam_points"] is DBNull ? null : Convert.ToInt32(reader["listening_exam_points"]),
                oralExamPoints: reader["oral_exam_points"] is DBNull ? null : Convert.ToInt32(reader["oral_exam_points"])));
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
        AddParameter(command, "@readingExamPoints", enrollment.ReadingExamPoints);
        AddParameter(command, "@writingExamPoints", enrollment.WritingExamPoints);
        AddParameter(command, "@listeningExamPoints", enrollment.ListeningExamPoints);
        AddParameter(command, "@oralExamPoints", enrollment.OralExamPoints);
        AddParameter(command, "@studentId", enrollment.StudentId);
        AddParameter(command, "@examId", enrollment.ExamId);
        command.ExecuteNonQuery();
    }
}
