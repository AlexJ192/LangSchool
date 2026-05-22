namespace LangSchool.Application.Domain;

public class CourseEnrollment
{
    public long StudentId { get; set; }
    public long CourseId { get; set; }
    public CourseEnrollmentStatus Status { get; set; }
    public int Grade { get; set; }

    public CourseEnrollment(long studentId, long courseId, CourseEnrollmentStatus status, int grade)
    {
        StudentId = studentId;
        CourseId = courseId;
        Status = status;
        Grade = grade;
    }

    public CourseEnrollment()
    {
        StudentId = -1;
        CourseId = -1;
        Status = CourseEnrollmentStatus.Deleted;
    }
}