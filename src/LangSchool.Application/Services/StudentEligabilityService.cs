using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class StudentEligabilityService: UserService, IStudentValidationRule
{
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionDbRepository;
    private readonly IExamEnrollmentRepository _examEnrollmentRepository;
    private readonly ICourseEnrollmentQueryRepository _courseEnrollmentQueryRepository;

    public StudentEligabilityService(IStudentRepository? studentRepository = null, ICourseRepository? courseRepository = null,ICourseEnrollmentQueryRepository? courseEnrollmentQueryRepository=null, IExamSessionDbRepository? examSessionDbRepository = null, IExamEnrollmentRepository? examEnrollmentRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _examSessionDbRepository = examSessionDbRepository ?? new ExamSessionDbRepository();
        _examEnrollmentRepository = examEnrollmentRepository ?? new ExamEnrollmentDbRepository();
        _courseEnrollmentQueryRepository=courseEnrollmentQueryRepository ?? new CourseEnrollmentQueryRepository();
    }
    public bool HasActiveCourseOrExam(long studentId)
    {
        var allCourses = _courseRepository.GetAllCourses();
        var activeCourses = allCourses.Where(course => course.Status == CourseStatus.Scheduled || course.Status == CourseStatus.Active);
        var allExams = _examSessionDbRepository.GetAllSessions();
        var activeExams = allExams.Where(exam => exam.Status == ExamSessionStatus.Scheduled);
        foreach (var course in activeCourses)
        {
            if (IsStudentEnrolledInCourse(studentId, course.Id)) return true;
        }
        foreach (var exam in activeExams)
        {
            if (IsStudentEnrolledInExam(studentId, exam.Id)) return true;
        }
        return false;
    }
    private bool IsStudentEnrolledInCourse(long studentId, long courseId)=>_courseEnrollmentQueryRepository.IsStudentEnrolledInCourse(studentId, courseId);
    private bool IsStudentEnrolledInExam(long studentId, long examId)=>_examEnrollmentRepository.IsStudentEnrolledInExam(studentId, examId);
    public void Validate(Student student)
    {
        ValidateUser(student);
        if (string.IsNullOrWhiteSpace(student.Id.ToString())) throw new Exception("Unesite Id studenta!");
        if (!Enum.IsDefined(typeof(EducationLevel), student.EducationLevel)) throw new Exception("Odaberite ispravnu stručnu spremu.");
    }
}