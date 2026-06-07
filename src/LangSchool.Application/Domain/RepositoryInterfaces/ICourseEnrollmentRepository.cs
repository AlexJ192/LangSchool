using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ICourseEnrollmentRepository
{
    void RequestCourseEnrollment(long studentId, long courseId);
    void CancelCourseEnrollmentRequest(long studentId, long courseId);
    void AcceptCourseEnrollment(long studentId, long courseId);
    void RejectCourseEnrollment(long studentId, long courseId, string reason);

    void RejectOverlappingCourseEnrollmentRequests(long studentId, DateOnly startDate, DateOnly endDate,
        long excludeCourseId);

    void DeleteStudentCourseEnrollments(long studentId);
    List<Course> GetCourseEnrollmentHistory(long studentId);
    Domain.CourseEnrollment GetCourseEnrollmentForStudent(long studentId, long courseId);

    public class CourseEnrollment
    {
        public long CourseId { get; set; }
        public string Course { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public LanguageLevel LanguageLevel { get; set; }
        public DateOnly StartDate { get; set; }
        public CourseEnrollmentStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public string? RejectionReason { get; set; }
    }
}
