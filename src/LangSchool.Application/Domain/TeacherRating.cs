namespace LangSchool.Application.Domain;

public class TeacherRating
{
    public long Id { get; private set; }
    public long StudentId { get; private set; }
    public long CourseId { get; private set; }
    public long TeacherId { get; private set; }
    public int Rating { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private TeacherRating() { }
    public static TeacherRating CreateNew(long studentId, long courseId, long teacherId, int rating)
    {
        if (rating < 1 || rating > 10) throw new ArgumentException("Ocena mora biti između 1 i 10.");
        return new TeacherRating
        {
            StudentId = studentId,
            CourseId = courseId,
            TeacherId = teacherId,
            Rating = rating,
            CreatedAt = DateTime.Now
        };
    }
    public static TeacherRating LoadFromDatabase(long id, long studentId, long courseId, long teacherId, int rating, DateTime createdAt)
    {
        return new TeacherRating
        {
            Id = id,
            StudentId = studentId,
            CourseId = courseId,
            TeacherId = teacherId,
            Rating = rating,
            CreatedAt = createdAt
        };
    }
}