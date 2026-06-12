using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class GradingRepository : BaseRepository,IGradingRepository
{
    public void RejectStudentCourseEnrollment(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @canceledStatus WHERE student_id = @studentId";
        AddParameter(command, "@canceledStatus", (int)CourseEnrollmentStatus.Rejected);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    public void AcceptStudentCourseEnrollment(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @acceptedStatus WHERE student_id = @studentId";
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    public void GradeStudent(long studentId, long courseId, int grade) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments " + "SET grade = @grade, status = @completedStatus " + "WHERE student_id = @studentId AND course_id = @courseId;";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        AddParameter(command, "@grade", grade);
        command.ExecuteNonQuery();
    }
}