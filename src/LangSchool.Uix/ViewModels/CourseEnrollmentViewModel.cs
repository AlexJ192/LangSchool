using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseEnrollmentViewModel  : BaseViewModel
{
    private readonly ICourseService _courseService;
    private readonly long _userId;
    private string _message = string.Empty;
    private bool _isError;
    private readonly ICourseEnrollmentService _courseEnrollmentService;
    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }
    public bool IsError
    {
        get => _isError;
        private set => SetProperty(ref _isError, value);
    }
    public CourseEnrollmentViewModel(Student student, CourseEnrollment enrollment)
    {
        StudentId = student.Id;
        StudentName = $"{student.Name} {student.Surname}";
        StudentEmail = student.EmailAddress;
        Status = enrollment.Status;
        Grade = enrollment.Grade;
        DateOfBirth = student.DateOfBirth.ToString(DateFormat);
        PenaltyPoints = student.PenaltyPoints;
        StudentsCourses = 
            ((new CourseEnrollmentService()).GetStudentsCourses(StudentId))
            .Select(c => c.Language + " " + c.LanguageLevel.ToString()).ToList();
    }
    public long StudentId { get; }
    public string StudentName { get; }
    public string StudentEmail { get; }
    public CourseEnrollmentStatus Status { get; }
    public string DateOfBirth { get; }
    public int PenaltyPoints { get; }
    public List<string> StudentsCourses { get; }
    public string StatusDisplay => Status switch
    {
        CourseEnrollmentStatus.Pending => "Na čekanju",
        CourseEnrollmentStatus.Accepted => "Prihvaćen",
        CourseEnrollmentStatus.Rejected => "Odbijen",
        CourseEnrollmentStatus.Withdrawn => "Otkazan",
        CourseEnrollmentStatus.Completed => "Završio",
        _ => "Nepoznato"
    };
    public int Grade { get; }
    public string GradeDisplay => Grade == 0 ? "Nije ocenjen" : Grade.ToString();
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public event Action? EnrollmentChanged;
    public CourseEnrollmentViewModel(ICourseService courseService, long userId, ICourseEnrollmentService? courseEnrollmentService = null) {
        _courseService = courseService;
        _userId = userId;
        _courseEnrollmentService = courseEnrollmentService ?? new CourseEnrollmentService();
    }
    public bool RequestEnrollment(long courseId)
    { try {
             _courseEnrollmentService.RequestCourseEnrollment(_userId, courseId);
            ShowMessage("Zahtev za prijavu je uspešno poslat", false);
            EnrollmentChanged?.Invoke();
            return true;
        }catch (CourseValidator.CourseValidationException ex) {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    public bool CancelEnrollment(long courseId) {
        try {
            _courseEnrollmentService.CancelEnrollmentRequest(_userId, courseId);
            ShowMessage("Zahtev za prijavu je uspešno otkazan", false);
            EnrollmentChanged?.Invoke();
            return true;
        } catch (CourseValidator.CourseValidationException ex) {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    private void ShowMessage(string message, bool isError) {
        Message = message;
        IsError = isError;
    }
}