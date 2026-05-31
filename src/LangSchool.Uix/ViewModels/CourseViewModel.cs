using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseViewModel : BaseViewModel
{
    private readonly CourseDisplayDto _course;
    private readonly ITeacherService _teacherService;
    private bool _canRequestWithdrawal;
    private bool _hasPendingWithdrawal;
    private bool _canRateTeacher;
    private bool _canGetRecommendations;
    private string? _teacherInfo;
    public CourseViewModel(CourseDisplayDto course)
    {
        _course = course;
        _teacherService = null;
    }
    public CourseViewModel(CourseDisplayDto course, ITeacherService teacherService=null)
    {
        _course = course;
        _teacherService = teacherService;
    }
    public long Id => _course.Id;
    public long TeacherId => _course.TeacherId;
    public string TeacherName => _course.TeacherName;
    public string Language => _course.Language;
    public int DurationInWeeks => _course.DurationInWeeks;
    public DateOnly StartDate => _course.StartDate;
    public DateOnly EndDate => _course.EndDate;
    public bool IsOnline => _course.IsOnline;
    public int? MaxStudents => _course.MaxStudents;
    public CourseStatus Status => _course.Status;
    public bool CreatedByDirector => _course.CreatedByDirector;
    public bool CanBeUpdated => _course.CanBeUpdated;
    public int CurrentEnrollments => _course.CurrentEnrollments;
    public int AvailableSpots => _course.AvailableSpots;
    public string TeacherInfo
    {
        get
        {
            if (_teacherInfo != null) return _teacherInfo;
            if (TeacherId == 0) return _teacherInfo = "Nije dodeljen";
            if (_teacherService != null)
            {
                var teacher = _teacherService.GetById(TeacherId);
                if (teacher == null) return _teacherInfo = "Predavač obrisan";
                _teacherInfo = $"{teacher.Name} {teacher.Surname}\n{teacher.Language}\n{teacher.LanguageLevel}";
                return _teacherInfo;
            }
            return _teacherInfo = string.IsNullOrWhiteSpace(TeacherName) ? $"Predavač ID: {TeacherId}" : TeacherName;
        }
    }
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
    public string StartDateDisplay => _course.StartDate.ToString(DateFormat);
    public string EndDateDisplay => _course.EndDate.ToString(DateFormat);
    public string DaysDisplay => _course.ClassDays.ToDisplayString();
    public string OnlineDisplay => _course.IsOnline ? "Da" : "Ne";
    public string MaxStudentsDisplay => _course.IsOnline ? "-" : (_course.MaxStudents?.ToString() ?? "-");
    public string BackgroundColor => IsDirectorMode ? (HasTeacher ? "White" : "#90EE90") : "White";
    public bool HasTeacher => _course.TeacherId > 0;
    public string StatusDisplay => _course.Status switch
    {
        CourseStatus.Scheduled => "Zakazano",
        CourseStatus.Active => "Aktivno",
        CourseStatus.Finished => "Završeno",
        CourseStatus.Cancelled => "Otkazano",
        CourseStatus.Closing => "Zavrsavanje",
        _ => "Neodređeno"
    };
    public bool IsStudentMode { get; set; }
    public bool IsDirectorMode { get; set; }
    public CourseEnrollmentStatus? EnrollmentStatus { get; set; }
    public bool CanRequestEnrollment => EnrollmentStatus == null || EnrollmentStatus == CourseEnrollmentStatus.Rejected;
    public bool CanCancelRequest => EnrollmentStatus == CourseEnrollmentStatus.Pending;
    public string EnrollmentButtonText => EnrollmentStatus switch
    { 
        CourseEnrollmentStatus.Pending => "Zahtev poslat",
        CourseEnrollmentStatus.Accepted => "Prihvaćen",
        CourseEnrollmentStatus.Rejected => "Odbijen",
        CourseEnrollmentStatus.Withdrawn => "Prijavi se",
        _ => "Prijavi se"
    };
    public bool EnrollmentButtonEnabled => EnrollmentStatus == null ||  (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Rejected) || (EnrollmentStatus == Application.Domain.CourseEnrollmentStatus.Withdrawn);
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
    public bool CanRateTeacher { get; set; }
    public bool CanGetRecommendations { get; set; }
}
