using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class StudentPerformanceRepository : BaseRepository,IStudentPerformanceRepository
{
    public List<StudentPerformance> GetStudentPerformanceForCourse(long courseId) {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT u.id as student_id,u.name,u.surname,u.email,COALESCE(ce.grade, 0) as grade,COALESCE(s.penalty_points, 0) as penalty_points FROM course_enrollments ce JOIN students s ON ce.student_id = s.id JOIN users u ON s.id = u.id WHERE ce.course_id = @courseId AND ce.status = @completedStatus AND u.is_deleted = false";
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@completedStatus", (int)CourseEnrollmentStatus.Completed);
        var results = new List<StudentPerformance>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) { results.Add(new StudentPerformance {
                StudentId = Convert.ToInt64(reader["student_id"]),
                StudentName = $"{reader["name"]} {reader["surname"]}",
                StudentEmail = reader["email"].ToString()!,
                Grade = Convert.ToInt32(reader["grade"]),
                PenaltyPoints = Convert.ToInt32(reader["penalty_points"])
            });
        } return results; }
    public List<Course> GetFinishedCourses() {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, teacher_id, language, language_level, duration_in_weeks, class_days, start_date, is_online, max_students, status FROM courses WHERE status = @finishedStatus ORDER BY start_date DESC";
        AddParameter(command, "@finishedStatus", (int)CourseStatus.Finished);
        var courses = new List<Course>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) { courses.Add(CourseDbRepository.MapDbRowToCourse(reader)); }
        return courses;
    }
}