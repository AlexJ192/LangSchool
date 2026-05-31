using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ExamSessionOverviewViewModel : BaseViewModel
{
    private readonly ExamSessionService _examSessionService;
    private readonly long _teacherId;
    private readonly bool _isStudent;
    private long? _editingSessionId;
    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];
    public bool IsStudentMode => _isStudent;
    public bool IsTeacherMode => !_isStudent;
    public bool IsEditing => _editingSessionId.HasValue;
    public string Message { get; private set; } = string.Empty;
    public bool IsError { get; private set; }

    public ExamSessionOverviewViewModel(ExamSessionService examSessionService, long teacherId, bool isStudent = false)
    {
        _examSessionService = examSessionService;
        _teacherId = teacherId;
        _isStudent = isStudent;
    }

    public ExamSessionOverviewViewModel(long teacherId, bool isStudent = false)
        : this(new ExamSessionService(), teacherId, isStudent)
    {
    }

    public void BeginEdit(long sessionId)
    {
        _editingSessionId = sessionId;
    }

    public void ClearEditing()
    {
        _editingSessionId = null;
    }

    public void LoadSessions(
        string? languageFilter = null,
        LanguageLevel? levelFilter = null,
        DateOnly? startDateFilter = null,
        DateOnly? endDateFilter = null,
        int? maxStudentsFilter = null)
    {
        Sessions.Clear();
        var allSessions = GetSessionsByRole();
        var filteredSessions = FilterSessions(allSessions, languageFilter, levelFilter, startDateFilter, endDateFilter, maxStudentsFilter);
        foreach (var session in filteredSessions)
        {
            Sessions.Add(new ExamSessionViewModel(session, showActions: !_isStudent));
        }
        ClearMessage();
    }

    public bool SaveSession(string language, LanguageLevel languageLevel, DateTime examDateTime, int maxStudents)
    {
        try
        {
            if (_editingSessionId.HasValue)
            {
                _examSessionService.Update(_editingSessionId.Value, _teacherId, language, languageLevel, examDateTime, maxStudents);
                ShowMessage("Termin je uspešno ažuriran.", isError: false);
            }
            else
            {
                _examSessionService.Create(_teacherId, language, languageLevel, examDateTime, maxStudents);
                ShowMessage("Termin je uspešno dodat.", isError: false);
            }
            return true;
        }
        catch (InvalidOperationException ex)
        {
            ShowMessage(ex.Message, isError: true);
            return false;
        }
    }

    public bool CancelSession(long sessionId)
    {
        try
        {
            _examSessionService.Cancel(sessionId);
            ShowMessage("Termin je uspešno otkazan.", isError: false);
            return true;
        }
        catch (InvalidOperationException ex)
        {
            ShowMessage(ex.Message, isError: true);
            return false;
        }
    }

    private List<ExamSession> GetSessionsByRole()
    {
        return _isStudent ? _examSessionService.GetAvailableSessions() : _examSessionService.GetByTeacherId(_teacherId);
    }

    private static List<ExamSession> FilterSessions(
        IEnumerable<ExamSession> sessions,
        string? languageFilter,
        LanguageLevel? levelFilter,
        DateOnly? startDateFilter,
        DateOnly? endDateFilter,
        int? maxStudentsFilter)
    {
        var filtered = sessions;

        if (!string.IsNullOrWhiteSpace(languageFilter))
        {
            filtered = filtered.Where(s => s.Language.Contains(languageFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (levelFilter.HasValue)
        {
            filtered = filtered.Where(s => s.LanguageLevel == levelFilter.Value);
        }

        if (startDateFilter.HasValue)
        {
            filtered = filtered.Where(s => DateOnly.FromDateTime(s.ExamDateTime) >= startDateFilter.Value);
        }

        if (endDateFilter.HasValue)
        {
            filtered = filtered.Where(s => DateOnly.FromDateTime(s.ExamDateTime) <= endDateFilter.Value);
        }

        if (maxStudentsFilter.HasValue)
        {
            filtered = filtered.Where(s => s.MaxStudents == maxStudentsFilter.Value);
        }

        return filtered.ToList();
    }

    private void ShowMessage(string message, bool isError)
    {
        Message = message;
        IsError = isError;
    }

    private void ClearMessage()
    {
        Message = string.Empty;
        IsError = false;
    }
}