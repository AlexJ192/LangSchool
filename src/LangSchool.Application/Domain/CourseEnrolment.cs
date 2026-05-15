namespace LangSchool.Application.Domain;

public class CourseEnrolment
{
    public long studentId { get; protected set; }
    public long courseId { get; protected set; }
    public CourseEnrolmentStatus status { get; set; }

    CourseEnrolment(long studentId, long courseId, CourseEnrolmentStatus status)
    {
        studentId = studentId;
        courseId = courseId;
        status = status;
    }
}