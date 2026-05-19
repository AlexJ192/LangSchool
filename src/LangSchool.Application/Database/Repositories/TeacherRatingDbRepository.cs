using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class TeacherRatingDbRepository:BaseRepository,ITeacherRatingRepository
{
    public TeacherRating? GetStudentAndCourse(long studentId, long courseId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, teacher_id, rating, created_at FROM teacher_ratings WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapToRating(reader) : null;
    }
    public List<TeacherRating> GetByTeacher(long teacherId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, teacher_id, rating, created_at FROM teacher_ratings WHERE teacher_id = @teacherId ORDER BY created_at DESC";
        AddParameter(command, "@teacherId", teacherId);
        var results = new List<TeacherRating>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapToRating(reader));
        }
        return results;
    }
    public List<TeacherRating> GetByStudent(long studentId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, teacher_id, rating, created_at FROM teacher_ratings WHERE student_id = @studentId ORDER BY created_at DESC";
        AddParameter(command, "@studentId", studentId);
        var results = new List<TeacherRating>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapToRating(reader));
        }
        return results;
    }
    public double GetAverageRatingForTeacher(long teacherId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT AVG(rating) FROM teacher_ratings WHERE teacher_id = @teacherId";
        AddParameter(command, "@teacherId", teacherId);
        var result = command.ExecuteScalar();
        return result == DBNull.Value ? 0 : Convert.ToDouble(result);
    }
    public void AddRating(TeacherRating rating)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO teacher_ratings (student_id, course_id, teacher_id, rating, created_at)VALUES (@studentId, @courseId, @teacherId, @rating, @createdAt)";
        AddParameter(command, "@studentId", rating.StudentId);
        AddParameter(command, "@courseId", rating.CourseId);
        AddParameter(command, "@teacherId", rating.TeacherId);
        AddParameter(command, "@rating", rating.Rating);
        AddParameter(command, "@createdAt", rating.CreatedAt);
        command.ExecuteNonQuery();
    }
    public bool HasRated(long studentId, long courseId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) > 0 FROM teacher_ratings WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        return Convert.ToBoolean(command.ExecuteScalar());
    }
    private static TeacherRating MapToRating(IDataRecord reader)
    {
        return TeacherRating.LoadFromDatabase(
            id: Convert.ToInt64(reader["id"]),
            studentId: Convert.ToInt64(reader["student_id"]),
            courseId: Convert.ToInt64(reader["course_id"]),
            teacherId: Convert.ToInt64(reader["teacher_id"]),
            rating: Convert.ToInt32(reader["rating"]),
            createdAt: Convert.ToDateTime(reader["created_at"])
        );
    }
}