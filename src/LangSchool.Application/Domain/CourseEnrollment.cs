namespace LangSchool.Application.Domain;

public class CourseEnrollment
{
    public long StudentId { get; set; }
    public long CourseId { get; set; }
    public CourseEnrollmentStatus Status { get; set; }

    public CourseEnrollment(long studentId, long courseId, CourseEnrollmentStatus status)
    {
        StudentId = studentId;
        CourseId = courseId;
        Status = status;
    }

    public CourseEnrollment()
    {
        StudentId = -1;
        CourseId = -1;
        Status = CourseEnrollmentStatus.Deleted;
    }
}