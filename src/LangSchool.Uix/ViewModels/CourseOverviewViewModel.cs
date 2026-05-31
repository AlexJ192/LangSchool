using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseOverviewViewModel:BaseViewModel
{
    private readonly ICourseService _courseService;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ITeacherService _teacherService;
    private readonly StudentService _studentService;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly EmailService _emailService;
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
    public string Message { get; private set; } = string.Empty;
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsError { get; private set; }
    public ICourseService GetCourseService() => _courseService;
    public ITeacherService GetTeacherService() => _teacherService;
    public long GetUserId() => _userId;
    public CourseDisplayDto? GetCourseById(long id) => _courseService.GetCourseById(id);
    public event Action? CoursesChanged;
    public StudentService GetStudentService() => _studentService;  
    public CourseEnrollmentService GetEnrollmentService() => _enrollmentService;  
    public EmailService GetEmailService() => _emailService; 
    public CourseOverviewViewModel(){}
   public CourseOverviewViewModel(ICourseService courseService, ITeacherService teacherService,StudentService studentService,CourseEnrollmentService enrollmentService,EmailService emailService,ICourseEnrollmentRepository enrollmentRepository, long userId, bool isStudent = false, bool isDirector = false)
    {
        _courseService = courseService;
        _teacherService = teacherService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _enrollmentRepository = enrollmentRepository;
        _userId = userId;
        _isStudent = isStudent;
        _isDirector = isDirector;
        _isTeacher = !isStudent && !isDirector;
    }
    public async Task LoadCourses()
    {
        Courses.Clear();
        var allCourses = GetCoursesByRole();
        var filteredCourses = FilterCourses(allCourses);
        foreach (var courseDto in filteredCourses)
        {
            var model=new CourseViewModel(courseDto,_teacherService);
            model.IsStudentMode = _isStudent;
            model.IsDirectorMode = _isDirector;
            if (_isStudent) model.EnrollmentStatus = _enrollmentRepository.GetCourseEnrollmentStatus(_userId, courseDto.Id);
            Courses.Add(model);
        }
        ClearMessage();
        CoursesChanged?.Invoke();
    }
    private List<CourseDisplayDto> GetCoursesByRole()
    {
        if (_isDirector) return _courseService.GetAllCourses();
        return _isStudent ? _courseService.GetAvailableCourses() : _courseService.GetCoursesByTeacher(_userId);
    }
    private List<CourseDisplayDto> FilterCourses(List<CourseDisplayDto> courses)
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
    private IEnumerable<CourseDisplayDto> FilterByLanguage(IEnumerable<CourseDisplayDto> courses)
    {
        if (string.IsNullOrWhiteSpace(LanguageFilter)) return courses;
        return courses.Where(course => course.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
    }
    private IEnumerable<CourseDisplayDto> FilterByLevel(IEnumerable<CourseDisplayDto> courses)
    {
        if (!LevelFilter.HasValue) return courses;
        return courses.Where(course => course.LanguageLevel == LevelFilter.Value);
    }
    private IEnumerable<CourseDisplayDto> FilterByStartDate(IEnumerable<CourseDisplayDto> courses)
    {
        if (!StartDate.HasValue) return courses;
        return courses.Where(course => course.StartDate >= StartDate.Value);
    }
    private IEnumerable<CourseDisplayDto> FilterByEndDate(IEnumerable<CourseDisplayDto> courses)
    {
        if (!EndDate.HasValue) return courses;
        return courses.Where(course => course.StartDate <= EndDate.Value);
    }
    private IEnumerable<CourseDisplayDto> FilterByDuration(IEnumerable<CourseDisplayDto> courses)
    {
        if (!DurationFilter.HasValue || DurationFilter.Value <= 0) return courses;
        return courses.Where(course => course.DurationInWeeks == DurationFilter.Value);
    }
    private IEnumerable<CourseDisplayDto> FilterByOnlineStatus(IEnumerable<CourseDisplayDto> courses)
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
        await MapCoursesToGrid(closingCourses);
    }
    private async Task MapCoursesToGrid(List<CourseDisplayDto> courses)
    {
        Courses.Clear();
        foreach (var courseDto in courses)
        {
            var model=new CourseViewModel(courseDto,_teacherService);
            model.IsStudentMode = _isStudent;
            if (_isStudent) model.EnrollmentStatus = _enrollmentRepository.GetCourseEnrollmentStatus(_userId, courseDto.Id);
            Courses.Add(model);
        }
        ClearMessage();
        CoursesChanged?.Invoke();
    }
}
