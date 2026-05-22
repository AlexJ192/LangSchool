using LangSchool.Application.Domain;

public class ExamSessionViewModel : BaseViewModel
{
    private readonly ExamSession _session;
    private bool _showActions;
    public int AvailableSpots { get; set; }
    public int Grade { get; set; }
    public string ExamStatus { get; set; }

    public ExamSessionViewModel(ExamSession session,bool showActions = true)
    {
        _session = session;
        _showActions = showActions;
    }

    public long Id => _session.Id;
    public long TeacherId => _session.TeacherId;
    public string Language => _session.Language;
    public string LanguageLevel => _session.LanguageLevel.ToString();
    public string ExamDateTime => _session.ExamDateTime.ToString(DateTimeFormat);
    public int MaxStudents => _session.MaxStudents;
    public string StatusDisplay => _session.Status switch
    {
        ExamSessionStatus.Scheduled => "Zakazano",
        ExamSessionStatus.Active => "Aktivno",
        ExamSessionStatus.Finished => "Završeno",
        ExamSessionStatus.Graded => "Ocenjeno",
        ExamSessionStatus.Cancelled => "Otkazano",
        _ => "Neodređeno"
    };
    public bool ShowActions => _showActions;
    public bool CanSendNotification => _session.Status == ExamSessionStatus.Graded;
}
