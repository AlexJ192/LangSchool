using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;
namespace LangSchool.Uix.ViewModels;
public class CourseOverviewViewModel:CourseBaseViewModel {
    private readonly bool _isStudent;
    private readonly bool _isDirector;
    private List<CourseDisplayDto> _allCourses = new();
    public ObservableCollection<CourseViewModel> Courses { get; } = new();
    public CourseFilterViewModel Filters { get; } = new();
    public CourseManagementViewModel Management { get; }     
    public CourseEnrollmentViewModel Enrollment { get; }
    public PaginationViewModel Pagination { get; } = new();
    public SortingViewModel Sorting { get; } = new();
    public CourseViewModel? SelectedCourse { get; set; }
    public string Message { get; private set; } = string.Empty;
    public bool IsError { get; private set; }
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool IsStudentMode => _isStudent;
    public bool IsDirectorMode => _isDirector;
    public bool IsTeacherMode => !_isStudent && !_isDirector;
    public CourseOverviewViewModel(ICourseService courseService, ITeacherService teacherService, StudentService studentService, CourseEnrollmentService enrollmentService, EmailService emailService, long userId, bool isStudent = false, bool isDirector = false) : base(courseService, teacherService, studentService, enrollmentService, emailService, userId) {
        _isStudent = isStudent;
        _isDirector = isDirector;
        Management = new CourseManagementViewModel(courseService, userId);
        Enrollment = new CourseEnrollmentViewModel(courseService, userId);
        Filters.PropertyChanged += (_, _) => LoadCourses();
        Management.CoursesChanged += () => LoadCourses();
        Enrollment.EnrollmentChanged += () => LoadCourses();
        Pagination.PageChanged += () => ApplyDisplay();
        Sorting.SortChanged += () => ApplyDisplay();
    }
    public void LoadCourses()
    {
        _allCourses = GetCoursesByRole();
        RefreshDisplay();  
    }
    private List<CourseDisplayDto> GetCoursesByRole() {
        if (_isDirector) return _courseService.GetAllCourses();
        return _isStudent ? _courseService.GetAvailableCourses() : _courseService.GetCoursesByTeacher(_userId);
    }
    public void ResetFilters() {
        Filters.Reset();
        LoadCourses();
    }
    public void Refresh() => LoadCourses();
    public void SortByLanguage() => Sorting.SortBy(CourseSortField.Language);
    public void SortByLanguageLevel() => Sorting.SortBy(CourseSortField.LanguageLevel);
    public void SortByStartDate() => Sorting.SortBy(CourseSortField.StartDate);
    public void SortByDuration() => Sorting.SortBy(CourseSortField.DurationInWeeks);
    public void SortByStatus() => Sorting.SortBy(CourseSortField.Status);
    public void SortByOnline() => Sorting.SortBy(CourseSortField.IsOnline);
    public async Task LoadClosingCourses() {
        var closingCourses = _courseService.GetClosingCourses(_userId);
        await MapCoursesToGrid(closingCourses);
    }
     private void ApplyDisplay() {
        var filtered = Filters.HasAnyFilter ? Filters.Apply(_allCourses) : _allCourses;
        var sorted = Sorting.Apply(filtered, ApplySorting);
        Pagination.TotalItems = sorted.Count;
        var paged = Pagination.Apply(sorted);
        Courses.Clear();
        foreach (var courseDto in paged) {
            var model = new CourseViewModel(courseDto, _teacherService);
            model.IsStudentMode = _isStudent;
            model.IsDirectorMode = _isDirector;
            Courses.Add(model);
        } 
        ClearMessage();
    }
    private IReadOnlyList<CourseDisplayDto> ApplySorting(IEnumerable<CourseDisplayDto> courses) {
        if (Sorting.CurrentSort == null) return courses.ToList().AsReadOnly();
        var query = courses.AsQueryable();
        switch (Sorting.CurrentSort.Field)
        {
            case CourseSortField.Language:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.Language)
                    : query.OrderByDescending(c => c.Language); break;
            case CourseSortField.LanguageLevel:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.LanguageLevel)
                    : query.OrderByDescending(c => c.LanguageLevel); break;
            case CourseSortField.StartDate:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.StartDate)
                    : query.OrderByDescending(c => c.StartDate); break;
            case CourseSortField.DurationInWeeks:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.DurationInWeeks)
                    : query.OrderByDescending(c => c.DurationInWeeks); break;
            case CourseSortField.ClassDays:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.ClassDaysValue)
                    : query.OrderByDescending(c => c.ClassDaysValue); break;
            case CourseSortField.Status:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.Status)
                    : query.OrderByDescending(c => c.Status); break;
            case CourseSortField.IsOnline:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.IsOnline)
                    : query.OrderByDescending(c => c.IsOnline); break;
            case CourseSortField.TeacherName:
                query = Sorting.CurrentSortDirection == SortDirection.Ascending
                    ? query.OrderBy(c => c.TeacherName)
                    : query.OrderByDescending(c => c.TeacherName); break;
            case CourseSortField.MaxStudents:
                if (Sorting.CurrentSortDirection == SortDirection.Ascending) query = query.OrderBy(c => c.MaxStudents ?? int.MaxValue);
                else query = query.OrderByDescending(c => c.MaxStudents ?? int.MaxValue);
                break;
        } return query.ToList().AsReadOnly(); }
    public void RefreshDisplay() {
        Pagination.CurrentPage = 1;
        ApplyDisplay();
    }
    private async Task MapCoursesToGrid(List<CourseDisplayDto> courses) {
        Courses.Clear();
        foreach (var courseDto in courses) {
            var model = new CourseViewModel(courseDto, _teacherService);
            model.IsStudentMode = _isStudent;
            Courses.Add(model);
        }
        ClearMessage();
    }
    private void ClearMessage() {
        Message = string.Empty;
        IsError = false;
    } }
