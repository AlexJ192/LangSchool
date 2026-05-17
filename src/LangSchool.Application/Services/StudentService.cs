using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class StudentService : UserService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionDbRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;

    public StudentService(IStudentRepository? studentRepository = null,ICourseRepository? courseRepository=null,IExamSessionDbRepository? examSessionDbRepository=null,ICourseEnrollmentRepository? enrollmentRepository=null)
    {
        _studentRepository = studentRepository ?? new StudentDbRepository();
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _examSessionDbRepository = examSessionDbRepository ?? new ExamSessionDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
    }
    public long RegisterStudent(Student student)
    {
        ValidateStudent(student);
        if (_studentRepository.GetByEmail(student.EmailAddress) != null) throw new UserValidationException("Student sa ovom email adresom već postoji!");
        return _studentRepository.Insert(student);
    }
    public void ValidateStudent(Student student)
    {
        ValidateUser(student);
        if (string.IsNullOrWhiteSpace(student.Id.ToString())) throw new Exception("Unesite Id studenta!");
        if (!Enum.IsDefined(typeof(EducationLevel), student.EducationLevel)) throw new Exception("Odaberite ispravnu stručnu spremu.");
    }

    public long CreateStudent(Student student)
    {
        ValidateStudent(student);
        if (_studentRepository.GetByEmail(student.EmailAddress) != null) throw new Exception("Predavac vec postoji!");
        return _studentRepository.Insert(student);
    }

    public int UpdateStudent(Student student)
    {
        ValidateStudent(student);
        Student existing = GetStudentById(student.Id);

        bool emailChangedToExistingOne = existing.EmailAddress != student.EmailAddress && _studentRepository.GetByEmail(student.EmailAddress) != null;
        if (emailChangedToExistingOne) throw new UserValidationException("Email adresa već postoji. Izaberite drugi email!");
        if (HasActiveCourseOrExam(student.Id)) throw new UserValidationException("Nije moguće izmeniti podatke dok ste prijavljeni na aktivan ispit ili kurs.");
        return _studentRepository.Update(student);
    }


    public int DeleteStudent(long studentId)
    {
        GetStudentById(studentId);
        _enrollmentRepository.DeleteStudentCourseEnrollments(studentId);
        return _studentRepository.Delete(studentId);
        
    }

    public Student GetStudentById(long studentId)
    {
        return _studentRepository.GetById(studentId) ?? throw new UserValidationException("Student nije pronađen.");
    }

    public bool HasActiveCourseOrExam(long studentId)
    {
        var allCourses = _courseRepository.GetAllCourses();
        var activeCourses = allCourses.Where(course => course.Status == CourseStatus.Scheduled || course.Status == CourseStatus.Active);
        var allExams=_examSessionDbRepository.GetAllSessions();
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

    private bool IsStudentEnrolledInCourse(long studentId, long courseId)
    {
        return _enrollmentRepository.IsStudentEnrolledInCourse(studentId, courseId);
    }
    
    private bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        return _enrollmentRepository.IsStudentEnrolledInExam(studentId, examId);

    }
    public void HasThreeOrMorePenaltyPoints(long studentId)
    {
        var hasThreeOrMorePenaltyPoints = _studentRepository.HasThreeOrMorePenaltyPoints(studentId);
        if (hasThreeOrMorePenaltyPoints)
        {
            _studentRepository.BlockStudent(studentId);
        }
    }

    public List<Student> GetAllStudents()
    {
        return _studentRepository.GetAll();
    }

    public void ReducePenaltyPointsMonthly()
    { 
        _studentRepository.ReducePenaltyPointsMonthly();
    }

    public void UnblockStudent(long studentId)
    {
        _studentRepository.UnblockStudent(studentId);
    }

    public void HasThreeOrMorePenaltyPoints(long studentId)
    {
        var hasThreeOrMorePenaltyPoints = _studentRepository.HasThreeOrMorePenaltyPoints(studentId);
        if (hasThreeOrMorePenaltyPoints)
        {
            _studentRepository.BlockStudent(studentId);
        }
    }

    public List<Student> GetAllStudents()
    {
        return _studentRepository.GetAll();
    }
    
    public void ReducePenaltyPointsMonthly()
    { 
        _studentRepository.ReducePenaltyPointsMonthly();
    }
    
    public void UnblockStudent(long studentId)
    {
        _studentRepository.UnblockStudent(studentId);
    }
}
