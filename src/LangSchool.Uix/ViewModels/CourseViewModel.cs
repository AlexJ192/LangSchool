using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class CourseViewModel : BaseViewModel
{
    private readonly Course _course;
    private bool _canRequestWithdrawal;
    private bool _hasPendingWithdrawal;
    private bool _canRateTeacher;
    private bool _canGetRecommendations;
    private readonly TeacherService _teacherService;

    public CourseViewModel(Course course, TeacherService teacherService = null)
    {
        _course = course;
        _teacherService = teacherService ?? new TeacherService(new TeacherDbRepository());
    }
    public long Id => _course.Id;
    public string Language => _course.Language;
    public bool IsStudentMode { get; set; }
    public bool IsDirectorMode { get; set; }
    public string LanguageLevel => _course.LanguageLevel switch
    {
        Application.Domain.LanguageLevel.A1 => "A1",
        Application.Domain.LanguageLevel.A2 => "A2",
        Application.Domain.LanguageLevel.B1 => "B1",
        Application.Domain.LanguageLevel.B2 => "B2",
        Application.Domain.LanguageLevel.C1 => "C1",
        Application.Domain.LanguageLevel.C2 => "C2",
        _ => _course.LanguageLevel.ToString()
    };
    public int DurationInWeeks => _course.DurationInWeeks;
    public bool CanBeUpdated => _course.CanBeUpdated;
    public string BackgroundColor => IsDirectorMode ? (HasTeacher ? "White" : "#90EE90") : "White";
    public bool HasTeacher => _course.TeacherId > 0;
    public string StartDateDisplay => _course.StartDate.ToString(DateFormat);
    public string DaysDisplay => FormatClassDays(_course.ClassDays);
    public string OnlineDisplay => _course.IsOnline ? "Da" : "Ne";
    public string MaxStudentsDisplay => _course.IsOnline ? "-" : (_course.MaxStudents?.ToString() ?? "-");

    public string StatusDisplay => _course.Status switch
    {
        CourseStatus.Scheduled => "Zakazano",
        CourseStatus.Active => "Aktivno",
        CourseStatus.Finished => "Završeno",
        CourseStatus.Cancelled => "Otkazano",
        CourseStatus.Closing => "Zavrsavanje",
        _ => "Neodređeno"
    };
    
    public string TeacherInfo
    {
        get
        {
            if (_course.TeacherId == null) return "Nije dodeljen";
            
            var teacher = _teacherService.GetAllTeachers().FirstOrDefault(t => t.Id == _course.TeacherId);
            if (teacher == null) return "Predavač obrisan";
            
            return $"{teacher.Name} {teacher.Surname}\n{teacher.Language}\n{teacher.LanguageLevel}";
        }
    }

    private static string FormatClassDays(ClassDays days)
    {
        var dayLabels = new List<string>();
        if (days.HasFlag(ClassDays.Monday)) dayLabels.Add("Ponedeljak");
        if (days.HasFlag(ClassDays.Tuesday)) dayLabels.Add("Utorak");
        if (days.HasFlag(ClassDays.Wednesday)) dayLabels.Add("Sreda");
        if (days.HasFlag(ClassDays.Thursday)) dayLabels.Add("Četvrtak");
        if (days.HasFlag(ClassDays.Friday)) dayLabels.Add("Petak");
        if (days.HasFlag(ClassDays.Saturday)) dayLabels.Add("Subota");
        if (days.HasFlag(ClassDays.Sunday)) dayLabels.Add("Nedelja");
        return dayLabels.Count == 0 ? "-" : string.Join(", ", dayLabels);
    }
    
    public CourseEnrollmentStatus? EnrollmentStatus { get; set; }
    public bool CanRequestEnrollment => EnrollmentStatus == null || (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Rejected);
    public bool CanCancelRequest => (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Pending);
    public string EnrollmentButtonText => EnrollmentStatus switch
    {
        Application.Domain.CourseEnrollmentStatus.Pending => "Zahtev poslat",
        Application.Domain.CourseEnrollmentStatus.Accepted => "Prihvaćen",
        Application.Domain.CourseEnrollmentStatus.Rejected => "Odbijen",
        Application.Domain.CourseEnrollmentStatus.Withdrawn => "Prijavi se",
        _ => "Prijavi se"
    };
    public bool CanRequestWithdrawal
    {
        get => _canRequestWithdrawal;
        set => _canRequestWithdrawal = value;
    }

    public bool HasPendingWithdrawal
    {
        get => _hasPendingWithdrawal;
        set => _hasPendingWithdrawal = value;
    }
    public bool EnrollmentButtonEnabled => EnrollmentStatus == null ||  (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Rejected) || (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Withdrawn);
    public bool CanRateTeacher { get; set; }
    public bool CanGetRecommendations { get; set; }
    public string EndDateDisplay => _course.EndDate.ToString(DateFormat);
}
