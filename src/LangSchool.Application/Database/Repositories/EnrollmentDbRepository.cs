using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

// TODO: Should probably be split into two repositories - CourseEnrollmentRepository and ExamEnrollmentRepository, but for now it's easier to keep them together
public class EnrollmentDbRepository : BaseRepository, IEnrollmentRepository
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
        command.CommandText = @"SELECT student_id, exam_id, status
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
                status: (ExamEnrollmentStatus)Convert.ToInt32(reader["status"])));
        }

        return enrollments;
    }

    public void UpdateExamEnrollment(ExamEnrollment enrollment)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE exam_enrollments
                                SET status = @status
                                WHERE student_id = @studentId
                                AND exam_id = @examId";
        AddParameter(command, "@status", (int)enrollment.Status);
        AddParameter(command, "@studentId", enrollment.StudentId);
        AddParameter(command, "@examId", enrollment.ExamId);
        command.ExecuteNonQuery();
    }
}
