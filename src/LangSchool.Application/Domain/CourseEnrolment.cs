namespace LangSchool.Application.Domain;

public class CourseEnrolment
{
    public long studentId { get; protected set; }
    public long courseId { get; protected set; }
    public EnrollmentStatus status { get; set; }

    CourseEnrolment(long studentId, long courseId, EnrollmentStatus status)
    {
        studentId = studentId;
        courseId = courseId;
        status = status;
    }
}