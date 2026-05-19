using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class ExamEnrollmentViewModel : BaseViewModel
{
    private readonly ExamEnrollment _enrollment;
    private readonly Student _student;

    public ExamEnrollmentViewModel(ExamEnrollment enrollment, Student student, bool isGradingMode = false)
    {
        _enrollment = enrollment;
        _student = student;
        IsGradingMode = isGradingMode;
        ReadingExamPointsInput = _enrollment.ReadingExamPoints?.ToString();
        WritingExamPointsInput = _enrollment.WritingExamPoints?.ToString();
        ListeningExamPointsInput = _enrollment.ListeningExamPoints?.ToString();
        OralExamPointsInput = _enrollment.OralExamPoints?.ToString();
    }

    public bool IsGradingMode { get; }
    public bool CanRemoveStudent => !IsGradingMode;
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
    public string? ReadingExamPointsInput { get; set; }
    public string? WritingExamPointsInput { get; set; }
    public string? ListeningExamPointsInput { get; set; }
    public string? OralExamPointsInput { get; set; }

    public bool TryBuildGrade(out ExamEnrollmentGrade? grade, out string? errorMessage)
    {
        grade = null;
        errorMessage = null;

        if (!TryParsePoints(ReadingExamPointsInput, ExamEnrollment.ReadingExamMaxPoints, out int reading))
        {
            errorMessage = $"Neispravan unos bodova za čitanje za studenta {StudentFullName}.";
            return false;
        }

        if (!TryParsePoints(WritingExamPointsInput, ExamEnrollment.WritingExamMaxPoints, out int writing))
        {
            errorMessage = $"Neispravan unos bodova za pisanje za studenta {StudentFullName}.";
            return false;
        }

        if (!TryParsePoints(ListeningExamPointsInput, ExamEnrollment.ListeningExamMaxPoints, out int listening))
        {
            errorMessage = $"Neispravan unos bodova za slušanje za studenta {StudentFullName}.";
            return false;
        }

        if (!TryParsePoints(OralExamPointsInput, ExamEnrollment.OralExamMaxPoints, out int oral))
        {
            errorMessage = $"Neispravan unos bodova za usmeni deo za studenta {StudentFullName}.";
            return false;
        }

        grade = new ExamEnrollmentGrade
        {
            StudentId = StudentId,
            ReadingExamPoints = reading,
            WritingExamPoints = writing,
            ListeningExamPoints = listening,
            OralExamPoints = oral
        };
        return true;
    }

    private static bool TryParsePoints(string? value, int max, out int parsed)
    {
        if (!int.TryParse(value, out parsed))
        {
            return false;
        }

        return parsed >= 0 && parsed <= max;
    }
}
