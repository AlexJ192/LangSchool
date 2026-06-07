using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;
using CourseEnrollment = LangSchool.Application.Domain.CourseEnrollment;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService : ICourseEnrollmentService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseQueryService _courseQueryService;
    private readonly CourseValidator _validator;

    public CourseEnrollmentService(ICourseRepository? courseRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null, ICourseQueryService? courseQueryService = null) {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _courseQueryService = courseQueryService ?? new CourseQueryService();
        var dateRangeValidator = new DateRangeValidator(_courseRepository, new ExamSessionDbRepository());
        var teacherValidator = new TeacherValidator();
        _validator = new CourseValidator(_courseRepository, dateRangeValidator, teacherValidator);
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId) {
        List<Student?> students = _enrollmentRepository.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null && student.IsDeleted == false);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId) {
        List<Course?> courses = _enrollmentRepository.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }

    public void RejectStudentEnrollment(long studentId) {
        _enrollmentRepository.RejectStudentCourseEnrollment(studentId);
    }
    
    public void AcceptStudentEnrollment(long studentId) {
        _enrollmentRepository.AcceptStudentCourseEnrollment(studentId);
    }

    public CourseEnrollmentStatus GetEnrollmentStatus(long studentId, long courseId) {
        var status = _enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        return status ?? CourseEnrollmentStatus.Deleted;
    }
    
    public CourseEnrollment? GetEnrollment(long studentId, long courseId) {
        var courseEnrollment = _enrollmentRepository.GetCourseEnrollmentForStudent(studentId, courseId);
        return (courseEnrollment.Status == CourseEnrollmentStatus.Deleted ||
                courseEnrollment.Status == CourseEnrollmentStatus.Withdrawn)
                ?null:courseEnrollment;
    }

    public void GradeStudent(long studentId, long courseId, int grade)=>_enrollmentRepository.GradeStudent(studentId, courseId, grade);
    
    public void RequestCourseEnrollment(long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateCourseIsAvailableForEnrollment(course); 
        _validator.ValidateStudentDoesNotHaveActiveCourse(_enrollmentRepository,studentId);
        _validator.ValidateNoExistingActiveRequest(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.RequestCourseEnrollment(studentId, courseId);
    }
    public void CancelEnrollmentRequest(long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        var status = _enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCancellationIsAllowed(course);
        _enrollmentRepository.CancelCourseEnrollmentRequest(studentId, courseId);
    }
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.AcceptCourseEnrollment(studentId, courseId);
        _enrollmentRepository.RejectOverlappingCourseEnrollmentRequests(studentId, course.StartDate, course.EndDate, courseId);
    }
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason) {
        var course =_courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _enrollmentRepository.RejectCourseEnrollment(studentId, courseId, reason);
    }
}