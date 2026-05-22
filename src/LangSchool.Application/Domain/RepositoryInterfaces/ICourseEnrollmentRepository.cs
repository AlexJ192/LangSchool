using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ICourseEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long examId);
    
    List<long> GetCourseEnrollmentIds(long courseId);
    List<Student?> GetCourseEnrollmentStudents(long courseId);
    List<Course?> GetStudentCourses(long studentId);
    List<long> GetStudentCoursesIds(long studentId);
    void RejectStudentCourseEnrollment(long studentId);
    void AcceptStudentCourseEnrollment(long studentId);
    
    void RequestCourseEnrollment(long studentId, long courseId);
    void CancelCourseEnrollmentRequest(long studentId, long courseId);

    CourseEnrollmentStatus? GetCourseEnrollmentStatus(long studentId, long courseId);
    List<Course> GetCoursesWithPendingEnrollments(long teacherId);
    List<Course> GetCoursesWithActiveEnrollments(long studentId);
    void AcceptCourseEnrollment(long studentId, long courseId);
    void RejectCourseEnrollment(long studentId, long courseId, string reason);

    void RejectOverlappingCourseEnrollmentRequests(long studentId, DateOnly startDate, DateOnly endDate,
        long excludeCourseId);

    bool HasActiveCourseEnrollment(long studentId);
    void DeleteStudentCourseEnrollments(long studentId);
    List<Course> GetCourseEnrollmentHistory(long studentId);
    List<Course> GetCompletedCourseEnrollments(long studentId);
    List<StudentPerformance> GetStudentPerformanceForCourse(long courseId);
    List<Course> GetFinishedCourses();
    Domain.CourseEnrollment GetCourseEnrollmentForStudent(long studentId, long courseId);
    public void GradeStudent(long studentId, long courseId, int grade);
}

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

public class StudentPerformance
{
    public long StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int PenaltyPoints { get; set; }
    public double Score { get; set; }
}