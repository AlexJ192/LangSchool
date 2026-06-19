using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.ExamSession;

namespace LangSchool.Uix.ViewModels;

public class ExamSessionFormViewModel : BaseViewModel
{
    private readonly ExamSessionService _examSessionService;
    private readonly long _teacherId;
    private readonly ExamSession? _existingSession;

    public string Language { get; set; } = string.Empty;
    public LanguageLevel SelectedLevel { get; set; } = LanguageLevel.A1;
    public DateTime? ExamDateTime { get; set; }
    public int MaxStudents { get; set; } = 20;

    public bool IsEditMode => _existingSession != null;
    public string Title => IsEditMode ? "Izmena ispitnog termina" : "Novi ispitni termin";
    public string ButtonText => IsEditMode ? "Sačuvaj izmenu" : "Dodaj termin";

    public string ErrorMessage { get; private set; } = string.Empty;
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public ExamSessionFormViewModel(ExamSessionService examSessionService, long teacherId, ExamSession? existingSession = null)
    {
        _examSessionService = examSessionService;
        _teacherId = teacherId;
        _existingSession = existingSession;

        if (existingSession != null) LoadSessionData();

    }

    private void LoadSessionData()
    {
        Language = _existingSession!.Language;
        SelectedLevel = _existingSession.LanguageLevel;
        ExamDateTime = _existingSession.ExamDateTime;
        MaxStudents = _existingSession.MaxStudents;
    }

    public bool CanSave()
    {
        if (string.IsNullOrWhiteSpace(Language)) return false;
        if (ExamDateTime == null) return false;
        if (MaxStudents <= 0) return false;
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
            if (_existingSession == null)
            {
                _examSessionService.Create(new ExamSessionInputDto
                {
                    TeacherId = _teacherId,
                    Language = Language,
                    LanguageLevel = SelectedLevel,
                    ExamDateTime = ExamDateTime!.Value,
                    MaxStudents = MaxStudents
                });
            }
            else
            {
                _examSessionService.Update(new ExamSessionInputDto
                {
                    Id = _existingSession.Id,
                    TeacherId = _teacherId,
                    Language = Language,
                    LanguageLevel = SelectedLevel,
                    ExamDateTime = ExamDateTime!.Value,
                    MaxStudents = MaxStudents
                });
            }
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }

    public bool Cancel()
    {
        try
        {
            if (_existingSession != null) _examSessionService.Cancel(_existingSession.Id);
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }

}
