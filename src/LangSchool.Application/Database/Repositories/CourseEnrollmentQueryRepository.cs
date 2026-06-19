using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class CourseEnrollmentQueryRepository : BaseRepository,ICourseEnrollmentQueryRepository
{
    public bool IsStudentEnrolledInCourse(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@courseId",courseId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    
    public CourseEnrollmentStatus? GetCourseEnrollmentStatus(long studentId, long courseId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT status FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        return command.ExecuteScalar() != null ? (CourseEnrollmentStatus)Convert.ToInt32(command.ExecuteScalar()) : null;
    }
    public bool HasActiveCourseEnrollment(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) > 0 FROM course_enrollments ce JOIN courses c ON ce.course_id = c.id WHERE ce.student_id = @studentId AND ce.status = @acceptedStatus AND ce.is_deleted= false AND c.status IN (@activeStatus, @scheduledStatus) AND c.start_date <= CURRENT_DATE AND (c.start_date + (c.duration_in_weeks * 7)) >= CURRENT_DATE";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@activeStatus", (int)CourseStatus.Active);
        AddParameter(command, "@scheduledStatus", (int)CourseStatus.Scheduled);
        return Convert.ToBoolean(command.ExecuteScalar());
    }
    public List<Course> GetCoursesWithActiveEnrollments(long studentId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id = @studentId AND ce.status = @acceptedStatus AND ce.is_deleted = false AND c.status IN (@activeStatus, @scheduledStatus) AND c.start_date <= CURRENT_DATE AND (c.start_date + (c.duration_in_weeks * 7)) >= CURRENT_DATE";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@activeStatus", (int)CourseStatus.Active);
        AddParameter(command, "@scheduledStatus", (int)CourseStatus.Scheduled);
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { courses.Add(CourseDbRepository.MapDbRowToCourse(reader)); }
        return courses;
    }
    public List<Course> GetCoursesWithPendingEnrollments(long teacherId) {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE c.teacher_id = @teacherId AND ce.status = @pendingStatus AND c.start_date > CURRENT_DATE";
        AddParameter(command, "@teacherId", teacherId);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { courses.Add(CourseDbRepository.MapDbRowToCourse(reader)); }
        return courses;
    }
    public List<Course> GetCompletedCourseEnrollments(long studentId) {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id = @studentId AND ce.status  IN (@acceptedStatus, @completedStatus) AND c.status = @finishedStatus ORDER BY c.start_date DESC";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        AddParameter(command, "@finishedStatus", (int)CourseStatus.Finished);
        var courses = new List<Course>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) { courses.Add(CourseDbRepository.MapDbRowToCourse(reader)); }
        return courses;
    }
    public List<long> GetCourseEnrollmentIds(long courseId) {
        List<long> studentIds = new();
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT student_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " + "WHERE ce.course_id = @courseId AND (ce.status = @acceptedStatus OR ce.status = @pendingStatus OR ce.status = @completedStatus) " + "AND s.is_blocked = false " + "AND ce.is_deleted = false;";
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { studentIds.Add(reader.GetInt64(0)); }
        return studentIds;
    }
    public List<Student?> GetCourseEnrollmentStudents(long courseId) {
        List<long> studentIds = GetCourseEnrollmentIds(courseId);
        return GetStudentsFromIds(studentIds);
    }
    private List<Student?> GetStudentsFromIds(List<long> studentIds) {
        List<Student?> students = new();
        StudentDbRepository studentRepository = new StudentDbRepository();
        foreach (long id in studentIds) { students.Add(studentRepository.GetById(id)); }
        return students;
    }
    public List<long> GetStudentCoursesIds(long studentId) {
        List<long> courseIds = new();
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT course_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " + "WHERE ce.student_id = @studentId AND (ce.status = @acceptedStatus OR ce.status = @completedStatus) " + "AND ce.is_deleted = false";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { courseIds.Add(reader.GetInt64(0)); }
        return courseIds;
    }
    public List<Course?> GetStudentCourses(long studentId) {
        List<long> studentIds = GetStudentCoursesIds(studentId);
        return GetCoursesFromIds(studentIds);
    }
    private List<Course?> GetCoursesFromIds(List<long> courseIds) {
        List<Course?> courses = new();
        CourseDbRepository courseRepository = new CourseDbRepository();
        foreach (long id in courseIds) { courses.Add(courseRepository.GetById(id)); }
        return courses;
    }

    public List<CourseEnrollment> GetAllEnrollments()
    {
        List<CourseEnrollment> enrollments = new();
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT student_id, course_id, status, COALESCE(grade, 0) AS grade " +
                              "FROM course_enrollments ce;";
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read()) { enrollments.Add(new CourseEnrollment(
            Convert.ToInt64(reader["student_id"]),
            Convert.ToInt64(reader["course_id"]),
            (CourseEnrollmentStatus) Convert.ToInt32(reader["status"]),
            Convert.ToInt32(reader["grade"]))); }
        return enrollments;
    }
}