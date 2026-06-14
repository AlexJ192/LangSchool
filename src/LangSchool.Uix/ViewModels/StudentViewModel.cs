using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class StudentViewModel: BaseViewModel
{
    private readonly Student _student;
    private readonly CourseEnrollment _courseEnrollment;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly List<Course> _courses;
    private static StudentService? _studentService;
    public List<Student> Students { get; set; } = new();
    public Student? SelectedStudent { get; set; }

    public StudentViewModel(Student student, CourseEnrollment courseEnrollment, CourseEnrollmentService? courses = null)
    {
        _student = student;
        _courseEnrollment = courseEnrollment;
        _enrollmentService = courses ?? Injector.CreateInstance<CourseEnrollmentService>();
        _courses = _enrollmentService.GetStudentsCourses(student.Id);
    }
    
    public StudentViewModel(StudentService? studentService)
    {
        _studentService =  studentService;
    }
    public long Id => _student.Id;
    public string NameDisplay => _student.Name;
    public string SurnameDisplay => _student.Surname;
    public string DateOfBirthDisplay => _student.DateOfBirth.ToString(DateFormat);
    public string EmailAddressDisplay => _student.EmailAddress;
    public int PenaltyPointsDisplay => _student.PenaltyPoints;

    public string StatusDisplay => _courseEnrollment.Status switch
    {
        CourseEnrollmentStatus.Pending => "Cekanje",
        CourseEnrollmentStatus.Accepted => "Prihvacen",
        CourseEnrollmentStatus.Rejected => "Odbijen",
        CourseEnrollmentStatus.Withdrawn => "Opozvan",
        CourseEnrollmentStatus.Completed => "Zavrsen",
        _ => "Obrisan"
    };

    public string GradeDisplay => 
        (_courseEnrollment.Grade == 0) ? 
            "Neocenjen":_courseEnrollment.Grade.ToString();
    
    public string FinishedCoursesDisplay => $"{_courses.Count} completed";

    public List<string> StudentsCourses => _courses.Select(c => c.Language + " " + c.LanguageLevel.ToString()).ToList();
    public void LoadBlockedStudents()
    {
        Students = _studentService.GetAllStudents().Where(s => s.IsBlocked).ToList();
    }
}