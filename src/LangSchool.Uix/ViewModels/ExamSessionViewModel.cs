using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

public class ExamSessionViewModel : BaseViewModel
{
    private readonly ExamSession _session;
    private bool _showActions;
    private string? _teacherInfo;
    private readonly ITeacherService? _teacherService;
    public int AvailableSpots { get; set; }
    public int Grade { get; set; }
    public string ExamStatus { get; set; }

    public ExamSessionViewModel(ExamSession session,bool showActions = true, ITeacherService? teacherService = null)
    {
        _session = session;
        _showActions = showActions;
        _teacherService = teacherService;
    }

    public long Id => _session.Id;
    public long TeacherId => _session.TeacherId;
    public string Language => _session.Language;
    public string LanguageLevel => _session.LanguageLevel.ToString();
    public string ExamDateTime => _session.ExamDateTime.ToString(DateTimeFormat);
    public DateTime ExamDateTimeValue => _session.ExamDateTime;
    public int MaxStudents => _session.MaxStudents;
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
            return _teacherInfo = string.IsNullOrWhiteSpace("") ? $"Predavač ID: {TeacherId}" : "0";
        }
    }
    public ExamSessionStatus Status => _session.Status;
    public string StatusDisplay => _session.Status switch
    {
        ExamSessionStatus.Scheduled => "Zakazano",
        ExamSessionStatus.Active => "Aktivno",
        ExamSessionStatus.Finished => "Završeno",
        ExamSessionStatus.Graded => "Ocenjeno",
        ExamSessionStatus.Cancelled => "Otkazano",
        ExamSessionStatus.Confirmed => "Potvrđeno",
        _ => "Neodređeno"
    };
    public string StatusColor => _session.Status switch
    {
        ExamSessionStatus.Scheduled => "#1E88E5",
        ExamSessionStatus.Confirmed => "#2E7D32",
        ExamSessionStatus.Active => "#D81B60",
        ExamSessionStatus.Finished => "#6D4C41",
        ExamSessionStatus.Graded => "#455A64",
        ExamSessionStatus.Cancelled => "#C62828",
        _ => "#2C3E50"
    };
    public bool ShowActions => _showActions;
    public bool CanSendNotification => _session.Status == ExamSessionStatus.Graded;
}
