using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class CourseOverviewViewModel:BaseViewModel
{
    private readonly CourseService _courseService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly long  _userId;
    private readonly bool _isStudent;
    private readonly bool _isDirector;
    private readonly bool _isTeacher;
    
    public ObservableCollection<CourseViewModel> Courses { get; } = new();
   
    public string LanguageFilter { get; set; } = string.Empty;
    public LanguageLevel? LevelFilter { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? DurationFilter { get; set; }
    public bool? IsOnlineFilter { get; set; }
    public bool IsStudentMode => _isStudent;
    public bool IsTeacherMode => _isTeacher; 
    public bool IsDirectorMode => _isDirector;
    public bool IsNotDirectorMode => !_isDirector;
    public CourseViewModel? SelectedCourse { get; set; }
    
    public CourseService CourseService => _courseService;
    public bool CanUpdateCourse(CourseViewModel? course) => course?.CanBeUpdated ?? false;
    public bool CanCancelCourse(CourseViewModel? course) => course?.CanBeUpdated ?? false;
    public bool CanDeleteCourse(CourseViewModel? course) => course != null;

    public string Message { get; private set; } = string.Empty;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsError { get; private set; }
    
    public event Action? CoursesChanged;
    
    public CourseOverviewViewModel(CourseService courseService, ICourseEnrollmentRepository enrollmentRepository, long userId, bool isStudent = false, bool isDirector = false)
    {
        _courseService = courseService;
        _enrollmentRepository = enrollmentRepository;
        _userId = userId;
        _isStudent = isStudent;
        _isDirector = isDirector;
        _isTeacher = !isStudent && !isDirector;
    }
    
    public CourseOverviewViewModel(
        long userId, 
        bool isStudent = false,
        CourseService? courseService = null, 
        ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _courseService = courseService ?? new CourseService();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _userId = userId;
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
            model.IsStudentMode = _isStudent;
            model.IsDirectorMode = _isDirector;
            if (_isStudent)
            {
                model.EnrollmentStatus = _enrollmentRepository.GetCourseEnrollmentStatus(_userId, course.Id);
            }
            Courses.Add(model);
        }
        ClearMessage();
        CoursesChanged?.Invoke();
    }
    
    private List<Course> GetCoursesByRole()
    {
        if (_isDirector)
        {
            return _courseService.GetAllCourses();
        }
        return _isStudent ? _courseService.GetAvailableCourses() : _courseService.GetCoursesByTeacher(_userId);
    }
    
    private List<Course> FilterCourses(List<Course> courses)
    {
        var filtered = courses.AsEnumerable();
        filtered = FilterByLanguage(filtered);
        filtered = FilterByLevel(filtered);
        filtered = FilterByStartDate(filtered);
        filtered = FilterByEndDate(filtered);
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
    
    private IEnumerable<Course> FilterByStartDate(IEnumerable<Course> courses)
    {
        if (!StartDate.HasValue) return courses;
        return courses.Where(course => course.StartDate >= StartDate.Value);
    }
    
    private IEnumerable<Course> FilterByEndDate(IEnumerable<Course> courses)
    {
        if (!EndDate.HasValue) return courses;
            
        return courses.Where(course => course.StartDate <= EndDate.Value);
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
        StartDate = null;
        EndDate = null;
        DurationFilter = null;
        IsOnlineFilter = null;
        _ = LoadCourses();
    }
    
    public void Refresh()=> _ = LoadCourses();
    
    public async Task<bool> CancelCourse(long courseId)
    {
        try
        {
            _courseService.CancelCourse(courseId);
            await LoadCourses();
            return true;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    
    public async Task<bool> DeleteCourse(long courseId)
    {
        try
        {
            _courseService.DeleteCourse(courseId);
            await LoadCourses();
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
            ShowMessage("Zahtev za prijavu je uspesno otkazan");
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
    
    public async Task LoadClosingCourses()
    {
        var closingCourses = _courseService.GetClosingCourses(_userId);
        MapCoursesToGrid(closingCourses);
    }

    private async Task MapCoursesToGrid(List<Course> courses)
    {
        Courses.Clear();
        
        foreach (var course in courses)
        {
            var model=new CourseViewModel(course);
            model.IsStudentMode = _isStudent;
            if (_isStudent)
            {
                model.EnrollmentStatus = _enrollmentRepository.GetCourseEnrollmentStatus(_userId, course.Id);
            }
            Courses.Add(model);
        }
        ClearMessage();
        CoursesChanged?.Invoke();
    }

}
