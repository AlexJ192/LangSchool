using LangSchool.Application.Domain;

public class ExamSessionViewModel : BaseViewModel
{
    private readonly ExamSession _session;

    public ExamSessionViewModel(ExamSession session)
    {
        _session = session;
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
        ExamSessionStatus.Cancelled => "Otkazano",
        _ => "Neodređeno"
    };

}
