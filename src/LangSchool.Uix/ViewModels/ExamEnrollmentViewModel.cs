using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class ExamEnrollmentViewModel : BaseViewModel
{
    private readonly ExamEnrollment _enrollment;
    private readonly Student _student;

    public ExamEnrollmentViewModel(ExamEnrollment enrollment, Student student)
    {
        _enrollment = enrollment;
        _student = student;
    }

    public long StudentId => _enrollment.StudentId;
    public long ExamId => _enrollment.ExamId;
    public ExamEnrollmentStatus Status => _enrollment.Status;
    public string StatusDisplay => _enrollment.Status switch
    {
        ExamEnrollmentStatus.Pending => "Na čekanju",
        ExamEnrollmentStatus.Rejected => "Odbijena",
        ExamEnrollmentStatus.Accepted => "Prihvaćena",
        ExamEnrollmentStatus.Passed => "Položeno",
        ExamEnrollmentStatus.Failed => "Nije položeno",
        _ => "Nepoznato"
    };
    public string StudentName => _student.Name;
    public string StudentSurname => _student.Surname;
    public string StudentFullName => $"{_student.Name} {_student.Surname}";
    public string StudentEmail => _student.EmailAddress;
    public string StudentPhoneNumber => _student.PhoneNumber;
    public string StudentGender => _student.Gender.ToString();
    public string StudentDateOfBirth => _student.DateOfBirth.ToString(DateFormat);
    public string StudentEducationLevel => _student.EducationLevel.ToString();
    public int StudentPenaltyPoints => _student.PenaltyPoints;
    public string StudentBlockedDisplay => _student.IsBlocked ? "Da" : "Ne";
}
