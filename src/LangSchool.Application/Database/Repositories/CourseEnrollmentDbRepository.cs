using System.Data;
using LangSchool.Application.Domain;
namespace LangSchool.Application.Database.Repositories;
public class CourseEnrollmentDbRepository : BaseRepository, ICourseEnrollmentRepository {
   
    public bool IsStudentEnrolledInExam(long studentId, long examId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@examId", examId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    public void RequestCourseEnrollment(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO course_enrollments (student_id, course_id, status, request_date) VALUES (@studentId, @courseId, @status, @requestDate) ON CONFLICT (student_id, course_id) DO UPDATE SET status = @status, request_date = @requestDate, rejection_reason = NULL";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)CourseEnrollmentStatus.Pending);
        AddParameter(command, "@requestDate", DateTime.Now);
        command.ExecuteNonQuery();
    }
    public void CancelCourseEnrollmentRequest(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @status WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)CourseEnrollmentStatus.Withdrawn);
        command.ExecuteNonQuery();
    }
    
    public void RejectOverlappingCourseEnrollmentRequests(long studentId, DateOnly startDate, DateOnly endDate, long excludeCourseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @rejectedStatus, rejection_reason = @reason FROM courses c WHERE course_enrollments.course_id = c.id AND course_enrollments.student_id = @studentId AND course_enrollments.status = @pendingStatus AND c.id != @excludeCourseId AND c.start_date < @endDate AND (c.start_date + (c.duration_in_weeks * 7)) > @startDate";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@rejectedStatus", (int)CourseEnrollmentStatus.Rejected);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);
        AddParameter(command, "@excludeCourseId", excludeCourseId);
        AddParameter(command, "@startDate", startDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@endDate", endDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@reason", "Zahtev odbijen, jer ste prihvaćeni na drugi kurs u istom vremenskom periodu.");
        command.ExecuteNonQuery();
    }
    public void DeleteStudentCourseEnrollments(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET is_deleted = true, status= @deletedStatus WHERE student_id= @studentId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@deletedStatus", (int)CourseEnrollmentStatus.Deleted);
        command.ExecuteNonQuery();
    }
    public List<Course> GetCourseEnrollmentHistory(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id= @studentId AND ce.status= @acceptedStatus AND (c.status= @completedStatus OR ce.is_deleted= true) ORDER BY c.start_date DESC";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { courses.Add(CourseDbRepository.MapDbRowToCourse(reader)); }
        return courses;
    }
    public void AcceptCourseEnrollment(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @status WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)CourseEnrollmentStatus.Accepted);
        command.ExecuteNonQuery();
    }
    public void RejectCourseEnrollment(long studentId, long courseId, string reason) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @status, rejection_reason = @reason WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)CourseEnrollmentStatus.Rejected);
        AddParameter(command, "@reason", reason);
        command.ExecuteNonQuery();
    }
    private Course? GetById(long courseId) {
        var courseRepo = new CourseDbRepository();
        return courseRepo.GetById(courseId);
    }
    public Domain.CourseEnrollment? GetCourseEnrollmentForStudent(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT course_id, student_id, COALESCE(grade, 0) AS grade, status FROM course_enrollments ce " + "WHERE ce.student_id = @studentId " + "AND ce.course_id = @courseId " + "AND (ce.status = @acceptedStatus OR ce.status = @completedStatus OR ce.status = @pendingStatus) " + "AND ce.is_deleted = false;";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);
        using IDataReader reader = command.ExecuteReader();
        if (reader.Read()) return new Domain.CourseEnrollment(Convert.ToInt64(reader["student_id"]), Convert.ToInt64(reader["course_id"]), (CourseEnrollmentStatus)Convert.ToInt32(reader["status"]), Convert.ToInt32(reader["grade"]));
        return null;
    }
    
}
