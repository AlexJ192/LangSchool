using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ExamSessionOverviewViewModel : BaseViewModel
{
    private readonly ExamSessionService _examSessionService;
    private readonly SmartExaminerAssignmentService _smartExaminerAssignmentService;
    private readonly long _teacherId;
    private readonly bool _isStudent;
    private readonly bool _isDirector;
    private long? _editingSessionId;
    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];
    private string _languageFilter = string.Empty;
    public string LanguageFilter { 
        get => _languageFilter;
        set { _languageFilter = value; OnPropertyChanged(); }
    }
    private LanguageLevel? _levelFilter;
    public LanguageLevel? LevelFilter { 
        get => _levelFilter;
        set { _levelFilter = value; OnPropertyChanged(); }
    }
    private DateOnly? _startDateFilter;
    public DateOnly? StartDateFilter { 
        get => _startDateFilter;
        set { _startDateFilter = value; OnPropertyChanged(); }
    }
    private DateOnly? _endDateFilter;
    public DateOnly? EndDateFilter { 
        get => _endDateFilter;
        set { _endDateFilter = value; OnPropertyChanged(); }
    }
    public int? MaxStudentsFilter { get; set; }
    public bool IsStudentMode => _isStudent;
    public bool IsTeacherMode => !_isStudent && !_isDirector;
    public bool IsDirectorMode => _isDirector;
    public bool IsNotDirectorMode => !_isDirector;
    public string Message { get; private set; } = string.Empty;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsError { get; private set; }
    public ExamSessionOverviewViewModel(long teacherId, bool isStudent = false, bool isDirector = false, ExamSessionService? examSessionService = null){
        _examSessionService = examSessionService ?? new ExamSessionService(new CourseCsvRepository());
        _smartExaminerAssignmentService = new SmartExaminerAssignmentService();
        _teacherId = teacherId;
        _isStudent = isStudent;
        _isDirector = isDirector;
    }
    public void LoadSessions()
    {
        Sessions.Clear();
        var allSessions = GetSessionsByRole();
        var filteredSessions = FilterSessions(allSessions);
        var teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
        foreach (var session in filteredSessions) {
            var showActions = !_isDirector && !_isStudent;
            Sessions.Add(new ExamSessionViewModel(session, showActions, teacherService));
        }
        ClearMessage();
    }
    public List<ExamSession> GetSessionsByRole() {
        if (_isStudent) return _examSessionService.GetAvailableSessions();
        if (_isDirector) return _examSessionService.GetAll();
        return _examSessionService.GetByTeacherId(_teacherId);
    }
    private List<ExamSession> FilterSessions(List<ExamSession> sessions) {
        var filtered = sessions.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(LanguageFilter))
            filtered = filtered.Where(session => session.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
        if (LevelFilter.HasValue)
            filtered = filtered.Where(session => session.LanguageLevel == LevelFilter.Value);
        if (StartDateFilter.HasValue)
            filtered = filtered.Where(session => DateOnly.FromDateTime(session.ExamDateTime) >= StartDateFilter.Value);
        if (EndDateFilter.HasValue)
            filtered = filtered.Where(session => DateOnly.FromDateTime(session.ExamDateTime) <= EndDateFilter.Value);
        if (MaxStudentsFilter.HasValue)
            filtered = filtered.Where(session => session.MaxStudents == MaxStudentsFilter.Value);
        return filtered.ToList();
    }
    public void SetEditingSessionId(long id) {
        _editingSessionId = id;
    }
    public void ClearEditingSessionId() {
        _editingSessionId = null;
    }
    public (bool success, string message) CreateSession(string language, LanguageLevel languageLevel, DateTime examDateTime, int maxStudents)
    {
        try
        {
            if (_isDirector && !_editingSessionId.HasValue) {
                var bestTeacher = _smartExaminerAssignmentService.FindBestExaminer(language, languageLevel, examDateTime);
                if (bestTeacher == null) {
                    return (false, "Nije pronađen odgovarajući ispitivač za zadati termin.");
                }
                _examSessionService.Create(bestTeacher.Id, language, languageLevel, examDateTime, maxStudents);
                LoadSessions();
                return (true,$"Ispitivač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen ispitu.");
            }
            else if (_editingSessionId.HasValue) {
                _examSessionService.Update(_editingSessionId.Value, _teacherId, language, languageLevel, examDateTime, maxStudents);
                LoadSessions();
                ClearEditingSessionId();
                return (true, "Termin je uspešno ažuriran.");
            }
            else {
                _examSessionService.Create(_teacherId, language, languageLevel, examDateTime, maxStudents);
                LoadSessions();
                return (true, "Termin je uspešno dodat.");
            }
        }
        catch (Exception ex) {
            return (false, ex.Message);
        }
    }
    public void ResetFilters() {
        LanguageFilter = string.Empty;
        LevelFilter = null;
        StartDateFilter = null;
        EndDateFilter = null;
        MaxStudentsFilter = null;
        LoadSessions();
    }
    public void SetFilters(string? languageFilter, LanguageLevel? levelFilter, DateOnly? startDateFilter, DateOnly? endDateFilter) {
        LanguageFilter = languageFilter ?? string.Empty;
        LevelFilter = levelFilter;
        StartDateFilter = startDateFilter;
        EndDateFilter = endDateFilter;
    }
    private void ClearMessage() {
        Message = string.Empty;
        IsError = false;
    }
    public (bool success, string message) CancelSession(ExamSessionViewModel selectedSession) {
        try {
            _examSessionService.Cancel(selectedSession.Id);
            LoadSessions();
            return (true, "Termin je uspešno otkazan.");
        }
        catch (Exception ex) {
            return (false, ex.Message);
        }
    }
    public (bool success, string message) UndoTeacher(ExamSessionViewModel selectedSession) {
        try
        {
            var teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
            teacherService.UndoTeacherExam(selectedSession.Id);
            LoadSessions();
            return (true, "Ispitivač više ne nadgleda ispit.");
        }
        catch (Exception ex) {
            return (false, ex.Message);
        }
    }
    public (bool success, string message) RedoTeacher(ExamSessionViewModel selectedSession, string language, LanguageLevel languageLevel, DateTime examDateTime, int maxStudents) {
        try
        {
            var bestTeacher = _smartExaminerAssignmentService.FindBestExaminer(language, languageLevel, examDateTime);
            if (bestTeacher == null) {
                return (false, "Nije pronađen odgovarajući ispitivač za zadati termin.");
            }
            _examSessionService.Update(selectedSession.Id, bestTeacher.Id, language, languageLevel, examDateTime, maxStudents);
            var undoRedoActionCsvRepository = new UndoRedoActionCsvRepository();
            var action = new UndoRedoAction("AssignTeacherToExam", "ExamSession", selectedSession.Id, 0, bestTeacher.Id, false, DateTime.Now);
            undoRedoActionCsvRepository.InsertAction(action);
            LoadSessions();
            return (true, $"Ispitivač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen ispitu.");
        }
        catch (Exception ex) {
            return (false, ex.Message);
        }
    }
}