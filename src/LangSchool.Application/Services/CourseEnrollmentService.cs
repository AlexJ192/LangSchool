using LangSchool.Application.Database.CsvRepositories;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Domain.CsvRepositoryInterfaces;
using LangSchool.Application.Services.ServiceInterfaces;
using CourseEnrollment = LangSchool.Application.Domain.CourseEnrollment;

namespace LangSchool.Application.Services;

public class CourseEnrollmentService : ICourseEnrollmentService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseEnrollmentQueryRepository _enrollmentQueryRepository;
    private readonly ICourseQueryService _courseQueryService;
    private readonly CourseValidator _validator;
    private readonly IGradingRepository _gradingRepository;
    private readonly ICourseEnrollmentCsvRepository _enrollmentCsvRepository;
    
    public CourseEnrollmentService(ICourseEnrollmentCsvRepository? enrollmentCsvRepository = null, ICourseRepository? courseRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null, ICourseQueryService? courseQueryService = null,ICourseEnrollmentQueryRepository? enrollmentQueryRepository = null,IGradingRepository? gradingRepository=null) {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _courseQueryService = courseQueryService ?? new CourseQueryService();
        _enrollmentQueryRepository = enrollmentQueryRepository ?? new CourseEnrollmentQueryRepository();
        _gradingRepository = gradingRepository ?? new GradingRepository();
        var dateRangeValidator = new DateRangeValidator(_courseRepository, new ExamSessionDbRepository());
        var teacherValidator = new TeacherValidator();
        _validator = new CourseValidator(_courseRepository, dateRangeValidator, teacherValidator);
        _enrollmentCsvRepository = enrollmentCsvRepository ?? new CourseEnrollmentCsvRepository();
        _enrollmentCsvRepository.SynchronizeWithDatabase(_enrollmentQueryRepository.GetAllEnrollments());
    }
    
    public List<Student> GetCourseEnrolledStudents(long courseId) {
        List<Student?> students = _enrollmentQueryRepository.GetCourseEnrollmentStudents(courseId);
        students.RemoveAll(student => student == null && student.IsDeleted == false);
        return students;
    }

    public List<Course> GetStudentsCourses(long studentId) {
        List<Course?> courses = _enrollmentQueryRepository.GetStudentCourses(studentId);
        courses.RemoveAll(course => course == null);
        return courses;
    }

    public void RejectStudentEnrollment(long studentId) {
        _gradingRepository.RejectStudentCourseEnrollment(studentId);
    }
    
    public void AcceptStudentEnrollment(long studentId) {
        _gradingRepository.AcceptStudentCourseEnrollment(studentId);
    }

    public CourseEnrollmentStatus GetEnrollmentStatus(long studentId, long courseId) {
        var status = _enrollmentQueryRepository.GetCourseEnrollmentStatus(studentId, courseId);
        return status ?? CourseEnrollmentStatus.Deleted;
    }
    
    public CourseEnrollment? GetEnrollment(long studentId, long courseId) {
        var courseEnrollment = _enrollmentRepository.GetCourseEnrollmentForStudent(studentId, courseId);
        return (courseEnrollment.Status == CourseEnrollmentStatus.Deleted ||
                courseEnrollment.Status == CourseEnrollmentStatus.Withdrawn)
                ?null:courseEnrollment;
    }

    public void GradeStudent(long studentId, long courseId, int grade)=>_gradingRepository.GradeStudent(studentId, courseId, grade);
    
    public void RequestCourseEnrollment(long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateCourseIsAvailableForEnrollment(course); 
        _validator.ValidateStudentDoesNotHaveActiveCourse(_enrollmentQueryRepository,studentId);
        _validator.ValidateNoExistingActiveRequest(_enrollmentQueryRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.RequestCourseEnrollment(studentId, courseId);
        _enrollmentCsvRepository.Insert(new CourseEnrollment(studentId, courseId, CourseEnrollmentStatus.Pending, 0));
    }
    public void CancelEnrollmentRequest(long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        var status = _enrollmentQueryRepository.GetCourseEnrollmentStatus(studentId, courseId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentQueryRepository,studentId, courseId);
        _validator.ValidateCancellationIsAllowed(course);
        _enrollmentRepository.CancelCourseEnrollmentRequest(studentId, courseId);
        _enrollmentCsvRepository.CancelCourseEnrollment(studentId, courseId);
    }
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentQueryRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.AcceptCourseEnrollment(studentId, courseId);
        _enrollmentRepository.RejectOverlappingCourseEnrollmentRequests(studentId, course.StartDate, course.EndDate, courseId);
        _enrollmentCsvRepository.AcceptCourseEnrollment(studentId, courseId);
    }
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason) {
        var course =_courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentQueryRepository,studentId, courseId);
        _enrollmentRepository.RejectCourseEnrollment(studentId, courseId, reason);
        _enrollmentCsvRepository.RejectCourseEnrollment(studentId, courseId);
    }
}