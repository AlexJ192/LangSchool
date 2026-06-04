using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class ExamEnrollmentViewModel : BaseViewModel
{
    private readonly ExamEnrollment _enrollment;
    private readonly Student _student;
    private readonly IExamEnrollmentService _examEnrollmentService;
    private readonly long _studentId;
    private ExamSessionViewModel? _selectedExam;
    public ExamSessionViewModel? SelectedExam
    {
        get => _selectedExam;
        set
        {
            _selectedExam = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasPassedExam));
            OnPropertyChanged(nameof(HasFailedThisExam));
            OnPropertyChanged(nameof(IsAlreadyEnrolled));
        }
    }
    public ObservableCollection<ExamSessionViewModel> AvailableExams { get; } = new();
    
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
    public ExamEnrollmentViewModel(long studentId, IExamEnrollmentService examEnrollmentService)
    {
        _studentId = studentId;
        _examEnrollmentService = examEnrollmentService;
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
    public bool HasPassedExam => SelectedExam != null && _examEnrollmentService.HasStudentPassedExam( _studentId, SelectedExam.Language, Enum.Parse<LanguageLevel>(SelectedExam.LanguageLevel));
    public bool HasFailedThisExam => SelectedExam != null && _examEnrollmentService.HasStudentFailedThisExam(_studentId, SelectedExam.Id);
    public bool IsAlreadyEnrolled => SelectedExam != null && _examEnrollmentService.HasStudentPassedLanguageLevel(_studentId, SelectedExam.Language, Enum.Parse<LanguageLevel>(SelectedExam.LanguageLevel));
    public bool HasAvailableExams => AvailableExams.Count > 0;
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
        if (!int.TryParse(value, out parsed)) {
            return false;
        }
        return parsed >= 0 && parsed <= max;
    }
    public async Task LoadData() {
        var exams = _examEnrollmentService.GetAvailableExamsForStudent(_studentId);
        AvailableExams.Clear();
        foreach (var exam in exams) {
            bool hasPassed = _examEnrollmentService.HasStudentPassedExam(_studentId, exam.Language, exam.LanguageLevel); 
            if (hasPassed) continue;
            var enrolledCount = _examEnrollmentService.GetEnrolledCountForExam(exam.Id); 
            var isEnrolled = _examEnrollmentService.IsStudentEnrolledInExam(_studentId, exam.Id); 
            if (!isEnrolled && (exam.MaxStudents - enrolledCount) > 0) { 
                exam.CurrentEnrolled = enrolledCount; 
                var viewModel = new ExamSessionViewModel(exam); 
                viewModel.AvailableSpots = exam.MaxStudents - enrolledCount; 
                AvailableExams.Add(viewModel); 
            }
        }
        OnPropertyChanged(nameof(HasAvailableExams));
    }
    public async Task EnrollStudentToExam(long examId) {
        _examEnrollmentService.EnrollStudentToExam(_studentId, examId);
        await LoadData();
        SelectedExam = null;
    }
    public void ClearSelection() {
        SelectedExam = null;
    }
}
