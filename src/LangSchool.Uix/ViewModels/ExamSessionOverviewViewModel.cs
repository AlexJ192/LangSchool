using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ExamSessionOverviewViewModel : BaseViewModel
{
    private readonly ExamSessionService _examSessionService;
    private readonly long _teacherId;
    private readonly bool _isStudent;
    private readonly bool _isDirector;
    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];
    public string LanguageFilter { get; set; } = string.Empty;
    public LanguageLevel? LevelFilter { get; set; }
    public DateOnly? StartDateFilter { get; set; }
    public DateOnly? EndDateFilter { get; set; }
    public int? MaxStudentsFilter { get; set; }
    public bool IsStudentMode => _isStudent;
    public bool IsTeacherMode => !_isStudent && !_isDirector;
    public bool IsDirectorMode => _isDirector;
    public bool IsNotDirectorMode => !_isDirector;
    public string Message { get; private set; } = string.Empty;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsError { get; private set; }

    public ExamSessionOverviewViewModel(ExamSessionService examSessionService, long teacherId, bool isStudent = false, bool isDirector = false)
    {
        _examSessionService = examSessionService;
        _teacherId = teacherId;
        _isStudent = isStudent;
        _isDirector = isDirector;
    }
    
    public void LoadSessions()
    {
        Sessions.Clear();
        var allSessions = GetSessionsByRole();
        var filteredSessions = FilterSessions(allSessions);
        foreach (var session in filteredSessions)
        {
            Sessions.Add(new ExamSessionViewModel(session));
        }
        ClearMessage();
    }
    private List<ExamSession> GetSessionsByRole()
    {
        if (_isStudent) return _examSessionService.GetAvailableSessions();
        if (_isDirector) return _examSessionService.GetAll();
        return _examSessionService.GetByTeacherId(_teacherId);
    }
    private List<ExamSession> FilterSessions(List<ExamSession> sessions)
    {
        var filtered = sessions.AsEnumerable();
        filtered = FilterByLanguage(filtered);
        filtered = FilterByLevel(filtered);
        filtered = FilterByStartDate(filtered);
        filtered = FilterByEndDate(filtered);
        filtered = FilterByMaxStudents(filtered);
        return filtered.ToList();
    }
    
    private IEnumerable<ExamSession> FilterByLanguage(IEnumerable<ExamSession> sessions)
    {
        if (string.IsNullOrWhiteSpace(LanguageFilter)) return sessions;
        return sessions.Where(s => s.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
    }
    
    private IEnumerable<ExamSession> FilterByLevel(IEnumerable<ExamSession> sessions)
    {
        if (!LevelFilter.HasValue) return sessions;
        return sessions.Where(s => s.LanguageLevel == LevelFilter.Value);
    }
    private IEnumerable<ExamSession> FilterByStartDate(IEnumerable<ExamSession> sessions)
    {
        if (!StartDateFilter.HasValue) return sessions;
        return sessions.Where(s => DateOnly.FromDateTime(s.ExamDateTime) >= StartDateFilter.Value);
    }
    
    private IEnumerable<ExamSession> FilterByEndDate(IEnumerable<ExamSession> sessions)
    {
        if (!EndDateFilter.HasValue) return sessions;
        return sessions.Where(s => DateOnly.FromDateTime(s.ExamDateTime) <= EndDateFilter.Value);
    }
    private IEnumerable<ExamSession> FilterByMaxStudents(IEnumerable<ExamSession> sessions)
    {
        if (!MaxStudentsFilter.HasValue) return sessions;
        return sessions.Where(s => s.MaxStudents == MaxStudentsFilter.Value);
    }
    public void ResetFilters()
    {
        LanguageFilter = string.Empty;
        LevelFilter = null;
        StartDateFilter = null;
        EndDateFilter = null;
        MaxStudentsFilter = null;
        LoadSessions();
    }
    
    public void Refresh()
    {
        LoadSessions();
    }
    
    private void ClearMessage()
    {
        Message = string.Empty;
        IsError = false;
    }
    
}