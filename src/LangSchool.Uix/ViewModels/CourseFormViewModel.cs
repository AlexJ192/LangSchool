using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class CourseFormViewModel : BaseViewModel
{
    private readonly CourseService _courseService;
    private long _teacherId;
    private readonly Course? _existingCourse;
    private readonly bool _isDirectorMode;
    public long TeacherId 
    {
        get => _teacherId;
        set => _teacherId = value;
    }
    
    public string Language { get; set; } = string.Empty;
    public LanguageLevel SelectedLevel { get; set; } = LanguageLevel.A1;
    public int DurationInWeeks { get; set; } = 4;
    public DateTime? StartDate { get; set; }
    public ClassDays SelectedDays { get; set; } = ClassDays.None;
    public bool IsOnline { get; set; } = true;
    public int? MaxStudents { get; set; }
    
    public bool IsEditMode => _existingCourse != null;
    public string Title => IsEditMode ? "Izmena kursa" : "Novi kurs";
    public bool ShowMaxStudents => !IsOnline;
    
    public string ErrorMessage { get; private set; } = string.Empty;
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
   
    public CourseFormViewModel(CourseService courseService, long teacherId, Course? existingCourse = null, bool isDirectorMode = false)
    {
        _courseService = courseService;
        _teacherId = teacherId;
        _existingCourse = existingCourse;
        _isDirectorMode = isDirectorMode;
        
        if (existingCourse != null)
        {
            LoadCourseData();
        }
    }
    
    private void LoadCourseData()
    {
        Language = _existingCourse!.Language;
        SelectedLevel = _existingCourse.LanguageLevel;
        DurationInWeeks = _existingCourse.DurationInWeeks;
        StartDate = _existingCourse.StartDate.ToDateTime(TimeOnly.MinValue);
        SelectedDays = _existingCourse.ClassDays;
        IsOnline = _existingCourse.IsOnline;
        MaxStudents = _existingCourse.MaxStudents;
    }
    
    public bool CanSave()
    {
        if (string.IsNullOrWhiteSpace(Language)) return false;
        if (StartDate == null) return false;
        if (SelectedDays == ClassDays.None) return false;
        if (!IsOnline && (MaxStudents == null || MaxStudents <= 0)) return false;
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
            var startDate = DateOnly.FromDateTime(StartDate!.Value);
            
            if (_existingCourse == null)
            {
                _courseService.CreateCourse(
                    _teacherId, Language, SelectedLevel, DurationInWeeks,
                    SelectedDays, startDate, IsOnline, MaxStudents, _isDirectorMode);
            }
            else
            {
                _courseService.UpdateCourse(
                    _existingCourse.Id, _teacherId, Language, SelectedLevel, DurationInWeeks,
                    SelectedDays, startDate, IsOnline, MaxStudents);
            }
            return true;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }
    
}