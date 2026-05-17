using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly StudentService _studentService;
    private readonly long _studentId;
    private Student? _originalStudent;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public EducationLevel EducationLevel { get; set; }
    public bool IsGenderEnabled { get; set; } = false;
    public int PenaltyPoints { get; set; } = 0;
    public string ErrorMessage { get; private set; } = string.Empty;
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public long StudentId => _studentId;
    public ProfileViewModel(StudentService studentService, long studentId)
    {
        _studentService = studentService;
        _studentId = studentId;
        LoadStudentData();
    }
    private void LoadStudentData()
    {
        _originalStudent = _studentService.GetStudentById(_studentId);
        
        Name = _originalStudent.Name;
        Surname = _originalStudent.Surname;
        Gender = _originalStudent.Gender;
        DateOfBirth = _originalStudent.DateOfBirth;
        PhoneNumber = _originalStudent.PhoneNumber;
        Email = _originalStudent.EmailAddress;
        Password = _originalStudent.Password;
        EducationLevel = _originalStudent.EducationLevel;
        PenaltyPoints = _originalStudent.PenaltyPoints;
    }
    public bool CanSave()
    {
        if (string.IsNullOrWhiteSpace(Name)) return false;
        if (string.IsNullOrWhiteSpace(Surname)) return false;
        if (string.IsNullOrWhiteSpace(PhoneNumber)) return false;
        if (string.IsNullOrWhiteSpace(Email)) return false;
        if (string.IsNullOrWhiteSpace(Password)) return false;
        if (DateOfBirth == DateTime.MinValue) return false;
        return true;
    }
    public bool Save()
    {
        ErrorMessage = string.Empty;
        
        if (!CanSave())
        {
            ErrorMessage = "Molimo popunite sva obavezna polja.";
            return false;
        }
        
        try
        {
            var updatedStudent = new Student(
                id: _studentId,
                name: Name,
                surname: Surname,
                gender: Gender,
                dateOfBirth: DateOfBirth,
                phoneNumber: PhoneNumber,
                emailAddress: Email,
                password: Password,
                educationLevel: EducationLevel,
                penaltyPoints: 0,
                isBlocked: false
            );
            
            _studentService.UpdateStudent(updatedStudent);
            return true;
        }
        catch (UserService.UserValidationException ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }
    public bool DeleteProfile()
    {
        try
        {
            _studentService.DeleteStudent(_studentId);
            return true;
        }
        catch (UserService.UserValidationException ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }
}