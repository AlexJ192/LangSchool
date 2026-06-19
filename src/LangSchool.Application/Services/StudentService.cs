using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class StudentService : UserService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IExamEnrollmentRepository _examEnrollmentRepository;
    private readonly ICourseEnrollmentRepository _courseEnrollmentRepository;
    private readonly StudentEligabilityService _eligability;
    private readonly StudentValidator _validator;
    
    public StudentService(IStudentRepository? studentRepository = null, IExamEnrollmentRepository? examEnrollmentRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _studentRepository = studentRepository ?? new StudentDbRepository();
        _examEnrollmentRepository = examEnrollmentRepository ?? new ExamEnrollmentDbRepository();
        _courseEnrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _validator = new StudentValidator(new IStudentValidationRule[]
        {
            new StudentEligabilityService()
        });
    }
    public long RegisterStudent(Student student)
    {
        _validator.Validate(student);
        if (_studentRepository.GetByEmail(student.EmailAddress) != null) throw new UserValidationException("Student sa ovom email adresom već postoji!");
        return _studentRepository.Insert(student);
    }
    public long CreateStudent(Student student)
    {
        _validator.Validate(student);
        if (_studentRepository.GetByEmail(student.EmailAddress) != null) throw new Exception("Predavac vec postoji!");
        return _studentRepository.Insert(student);
    }
    public int UpdateStudent(Student student)
    {
        _validator.Validate(student);
        Student existing = GetStudentById(student.Id);
        bool emailChangedToExistingOne = existing.EmailAddress != student.EmailAddress && _studentRepository.GetByEmail(student.EmailAddress) != null;
        if (emailChangedToExistingOne) throw new UserValidationException("Email adresa već postoji. Izaberite drugi email!");
        if (_eligability.HasActiveCourseOrExam(student.Id)) throw new UserValidationException("Nije moguće izmeniti podatke dok ste prijavljeni na aktivan ispit ili kurs.");
        return _studentRepository.Update(student);
    }
    public int DeleteStudent(long studentId)
    {
        GetStudentById(studentId);
        _examEnrollmentRepository.DeleteStudentExamEnrollments(studentId);
        _courseEnrollmentRepository.DeleteStudentCourseEnrollments(studentId);
        return _studentRepository.Delete(studentId);
    }
    public Student GetStudentById(long studentId)=>_studentRepository.GetById(studentId) ?? throw new UserValidationException("Student nije pronađen.");
    public List<Student> GetAllStudents()=>_studentRepository.GetAll();
    public void ReducePenaltyPointsMonthly()=>_studentRepository.ReducePenaltyPointsMonthly();
    public void UnblockStudent(long studentId)=>_studentRepository.UnblockStudent(studentId);
    public Student? GetById(long studentId)
    {
        var hasThreeOrMorePenaltyPoints = _studentRepository.HasThreeOrMorePenaltyPoints(studentId);
        if (hasThreeOrMorePenaltyPoints) _studentRepository.BlockStudent(studentId);
        return _studentRepository.GetById(studentId);
    }
    public void PenalizeStudent(long studentId, long courseId)
    {
        _studentRepository.IncrementPenaltyPoints(studentId); 
        _studentRepository.HasThreeOrMorePenaltyPoints(studentId);
        PenaltyPointsRepository.AddPenaltyPoint(studentId, courseId);
    }
}
