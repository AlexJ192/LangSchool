using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class CourseOverviewViewModel:BaseViewModel
{
    private readonly CourseService _courseService;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly long  _userId;
    private readonly long _teacherId;
    private readonly bool _isStudent;
    
    public ObservableCollection<CourseViewModel> Courses { get; } = new();
   
    public string LanguageFilter { get; set; } = string.Empty;
    public LanguageLevel? LevelFilter { get; set; }
    public DateOnly? StartDateFrom { get; set; }
    public DateOnly? StartDateTo { get; set; }
    public int? DurationFilter { get; set; }
    public bool? IsOnlineFilter { get; set; }
    public bool IsStudentMode => _isStudent;
    public bool IsTeacherMode => !_isStudent;
    public CourseViewModel? SelectedCourse { get; set; }
    
    public bool CanUpdateCourse(CourseViewModel? course) => course?.CanBeUpdated ?? false;
    public bool CanCancelCourse(CourseViewModel? course) => course?.CanBeUpdated ?? false;
    public bool CanDeleteCourse(CourseViewModel? course) => course != null;

    public string Message { get; private set; } = string.Empty;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsError { get; private set; }
    
    public CourseOverviewViewModel(CourseService courseService,IEnrollmentRepository enrollmentRepository, long teacherId, bool isStudent = false)
    {
        _courseService = courseService;
        _enrollmentRepository = enrollmentRepository;
        _teacherId = teacherId;
        _isStudent = isStudent;
    }
    
    public async Task LoadCourses()
    {
        Courses.Clear();
        
        var allCourses = GetCoursesByRole();
        var filteredCourses = FilterCourses(allCourses);
        
        foreach (var course in filteredCourses)
        {
            var model=new CourseViewModel(course);
            if (_isStudent)
            {
                model.EnrollmentStatus = _enrollmentRepository.GetEnrollmentStatus(_userId, course.Id);
            }
            Courses.Add(model);
        }
        ClearMessage();
    }
    
    private List<Course> GetCoursesByRole()
    {
        return _isStudent ? _courseService.GetAvailableCourses() : _courseService.GetCoursesByTeacher(_teacherId);
    }
    
    private List<Course> FilterCourses(List<Course> courses)
    {
        var filtered = courses.AsEnumerable();
        filtered = FilterByLanguage(filtered);
        filtered = FilterByLevel(filtered);
        filtered = FilterByStartDateFrom(filtered);
        filtered = FilterByStartDateTo(filtered);
        filtered = FilterByDuration(filtered);
        filtered = FilterByOnlineStatus(filtered);
        return filtered.ToList();
    }
    private IEnumerable<Course> FilterByLanguage(IEnumerable<Course> courses)
    {
        if (string.IsNullOrWhiteSpace(LanguageFilter)) return courses;
        return courses.Where(course => course.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
    }
    
    private IEnumerable<Course> FilterByLevel(IEnumerable<Course> courses)
    {
        if (!LevelFilter.HasValue) return courses;
        return courses.Where(course => course.LanguageLevel == LevelFilter.Value);
    }
    
    private IEnumerable<Course> FilterByStartDateFrom(IEnumerable<Course> courses)
    {
        if (!StartDateFrom.HasValue) return courses;
        return courses.Where(course => course.StartDate >= StartDateFrom.Value);
    }
    
    private IEnumerable<Course> FilterByStartDateTo(IEnumerable<Course> courses)
    {
        if (!StartDateTo.HasValue) return courses;
            
        return courses.Where(course => course.StartDate <= StartDateTo.Value);
    }
    
    private IEnumerable<Course> FilterByDuration(IEnumerable<Course> courses)
    {
        if (!DurationFilter.HasValue || DurationFilter.Value <= 0) return courses;
        return courses.Where(course => course.DurationInWeeks == DurationFilter.Value);
    }
    
    private IEnumerable<Course> FilterByOnlineStatus(IEnumerable<Course> courses)
    {
        if (!IsOnlineFilter.HasValue) return courses;
        return courses.Where(course => course.IsOnline == IsOnlineFilter.Value);
    }
    
    public void ResetFilters()
    {
        LanguageFilter = string.Empty;
        LevelFilter = null;
        StartDateFrom = null;
        StartDateTo = null;
        DurationFilter = null;
        IsOnlineFilter = null;
        LoadCourses();
    }
    
    public void Refresh()=> _= LoadCourses();
    
    public bool CancelCourse(long courseId)
    {
        try
        {
            _courseService.CancelCourse(courseId);
            LoadCourses();
            return true;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    
    public bool DeleteCourse(long courseId)
    {
        try
        {
            _courseService.DeleteCourse(courseId);
            LoadCourses();
            return true;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            ShowMessage(ex.Message, true);
            return false;
        }
    }

    public async Task<bool> RequestEnrollment(long courseId)
    {
        try
        {
            _courseService.RequestCourseEnrollment(_userId, courseId);
            await LoadCourses();
            ShowMessage("Zahtev za prijavu je uspešno poslat", false);
            return true;
        }
        catch(CourseValidator.CourseValidationException ex)
        {
            ShowMessage(ex.Message, true);
            return false;
        }
    }

    public async Task<bool> CancelEnrollment(long courseId)
    {
        try
        {
            _courseService.CancelEnrollmentRequest(_userId, courseId);
            await LoadCourses();
            ShowMessage("Zahte za prijavu je uspesno otkazan");
            return true;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    
    private void ClearMessage()
    {
        Message = string.Empty;
        IsError = false;
    }

    private void ShowMessage(string message, bool isError = false)
    {
        Message = message;
        IsError = isError;
    }
    
    

}