namespace LangSchool.Application.Domain;

public class CourseEnrollment
{
    public long StudentId { get; set; }
    public long CourseId { get; set; }
    public EnrollmentStatus Status { get; set; }

    public CourseEnrollment(long studentId, long courseId, EnrollmentStatus status)
    {
        StudentId = studentId;
        CourseId = courseId;
        Status = status;
    }

    public CourseEnrollment()
    {
        StudentId = -1;
        CourseId = -1;
        Status = EnrollmentStatus.Deleted;
    }
}