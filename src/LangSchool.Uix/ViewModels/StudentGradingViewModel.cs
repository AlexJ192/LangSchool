using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class StudentGradingViewModel: BaseViewModel
{
    private readonly Student _student;
    private readonly CourseEnrollment _courseEnrollment;
    private static StudentService? _studentService;
    public List<Student> Students { get; set; } = new();
    public Student? SelectedStudent { get; set; }

    /*public StudentGradingViewModel(Student student, CourseEnrollment courseEnrollment)
    {
        _student = student;
        _courseEnrollment = courseEnrollment;
    }*/
    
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
}