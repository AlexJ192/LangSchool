using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ExamEnrollmentDbRepository : BaseRepository, IExamEnrollmentRepository
{
    public List<ExamEnrollment> GetExamEnrollments(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT student_id, exam_id, status,
                                       reading_exam_points, writing_exam_points,
                                       listening_exam_points, oral_exam_points
                                FROM exam_enrollments
                                WHERE exam_id = @examId";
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
}
