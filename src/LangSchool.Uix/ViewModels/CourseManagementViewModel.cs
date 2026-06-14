using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseManagementViewModel : BaseViewModel {
    private readonly ICourseService _courseService;
    private readonly long _userId;
    private string _message = string.Empty;
    private bool _isError;
    private readonly ICourseQueryService _courseQueryService;
    public string Message {
        get => _message;
        private set => SetProperty(ref _message, value);
    }
    public bool IsError {
        get => _isError;
        private set => SetProperty(ref _isError, value);
    }
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public event Action? CoursesChanged;
    public CourseManagementViewModel(ICourseService courseService, long userId,ICourseQueryService? courseQueryService=null)
    {
        _courseService = courseService;
        _userId = userId;
        _courseQueryService = courseQueryService ?? Injector.CreateInstance<ICourseQueryService>();
    }
    public async Task<bool> CancelCourse(long courseId)
    {
        try {
            _courseService.CancelCourse(courseId);
            ShowMessage("Kurs je uspešno otkazan", false);
            CoursesChanged?.Invoke();
            return true;
        }catch (CourseValidator.CourseValidationException ex){
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    public async Task<bool> DeleteCourse(long courseId)
    { try {
            _courseService.DeleteCourse(courseId);
            ShowMessage("Kurs je uspešno obrisan", false);
            CoursesChanged?.Invoke();
            return true;
        }catch (CourseValidator.CourseValidationException ex) {
            ShowMessage(ex.Message, true);
            return false;
        }
    }
    public async Task<List<CourseDisplayDto>> GetClosingCourses() => _courseQueryService.GetClosingCourses(_userId);
    private void ShowMessage(string message, bool isError) {
        Message = message;
        IsError = isError;
    }

}