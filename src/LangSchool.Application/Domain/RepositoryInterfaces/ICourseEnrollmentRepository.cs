using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ICourseEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long courseId);
    List<long> GetCourseEnrollmentIds(long courseId);
    List<Student?> GetCourseEnrollmentStudents(long courseId);
    List<Course?> GetStudentCourses(long studentId);
    List<long> GetStudentCoursesIds(long studentId);
    void RejectStudentCourseEnrollment(long studentId);
    void AcceptStudentCourseEnrollment(long studentId);
    
    void RequestCourseEnrollment(long studentId, long courseId);
    void CancelEnrollmentRequest(long studentId, long courseId);
    
    EnrollmentStatus? GetEnrollmentStatus(long studentId, long courseId);
    List<Course> GetPendingEnrollments(long teacherId);
    List<Course> GetActiveCourses(long studentId);
    void AcceptStudent(long studentId, long courseId);
    void RejectStudent(long studentId, long courseId, string reason);
    void RejectOverlappingRequests(long studentId, DateOnly startDate, DateOnly endDate, long excludeCourseId);
    bool HasActiveCourse(long studentId);
    void DeleteStudentEnrollment(long studentId);
    List<Course> GetCourseHistory(long studentId);
    List<Course> GetCompletedCourses(long studentId);
    List<Domain.CourseEnrollment> AutoAcceptPendingEnrollments();
    
    
    public class CourseEnrollment
    {
        public long CourseId { get; set; }
        public string Course { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public LanguageLevel LanguageLevel { get; set; }
        public DateOnly StartDate { get; set; }
        public EnrollmentStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public string? RejectionReason { get; set; }
    }
}