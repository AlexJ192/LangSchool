using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly StudentService _studentService;
    
    public string Name { get; set; }=string.Empty;
    public string Surname { get; set; } = string.Empty;
    public Gender Gender { get; set; } = Gender.Male;
    public DateTime DateOfBirth {get; set;} = DateTime.Today.AddYears(-20);
    public string PhoneNumber { get; set; }=string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; }=string.Empty;
    public EducationLevel EducationLevel { get; set; } = EducationLevel.HighSchool;
    
    public string ErrorMessage { get;private  set; }=string.Empty;
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public RegisterViewModel(StudentService studentService)
    {
        _studentService = studentService;
    }

    public bool Register()
    {
        ErrorMessage=string.Empty;
        try
        {
            var student = new Student(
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
            _studentService.RegisterStudent(student);
            return true;
        }
        catch (UserService.UserValidationException ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
        catch (Exception)
        {
            ErrorMessage = "Već postoji uneti email. Unesite drugi.";
            return false;
        }
    }
    public void ClearForm()
    {
        Name = string.Empty;
        Surname = string.Empty;
        Gender = Gender.Male;
        DateOfBirth = DateTime.Today.AddYears(-20);
        PhoneNumber = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        EducationLevel = EducationLevel.HighSchool;
        ErrorMessage = string.Empty;
    }
}