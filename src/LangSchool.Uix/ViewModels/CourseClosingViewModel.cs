using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseClosingViewModel : BaseViewModel
{
   
    private readonly ICourseClosureService _closureService;
    private readonly ICourseQueryService _queryService;
    public CourseDisplayDto Course { get; private set; }
    public DateTime? SelectedDate { get; set; }
    public bool NextLevelEnabled => Course.LanguageLevel != LanguageLevel.C2;
    
    public CourseClosingViewModel(long courseId,ICourseQueryService? queryService=null,ICourseClosureService? closureService=null)
    {
        _queryService = queryService  ?? Injector.CreateInstance<ICourseQueryService>();
        Course = _queryService.GetExistingCourse(courseId);
        SelectedDate = DateTime.Today.AddDays(7);
        //_closureService=closureService ?? Injector.CreateInstance<ICourseClosureService>();
        _closureService=closureService ?? new CourseClosureService(new CourseCsvRepository());
    }
    public bool CanClose()
    {
        return SelectedDate.HasValue && SelectedDate.Value.Date >= DateTime.Today.AddDays(7);
    }
    public void CloseCourseSameLevel()
    {
        if (!CanClose()) return;
        var startDate = DateOnly.FromDateTime(SelectedDate!.Value);
        var newCourseDto = new CourseDisplayDto
        {
            Id = 0,
            TeacherId = Course.TeacherId,
            Language = Course.Language,
            LanguageLevel = Course.LanguageLevel,
            DurationInWeeks = Course.DurationInWeeks,
            ClassDays = Course.ClassDays,
            StartDate = startDate,
            IsOnline = Course.IsOnline,
            MaxStudents = Course.MaxStudents,
            Status = CourseStatus.Scheduled,
            CreatedByDirector = Course.CreatedByDirector
        };
        _closureService.RescheduleFinishedCourse(newCourseDto);
    }
    public void CloseCourseNextLevel()
    {
        if (!CanClose()) return;
        var nextLevel = (LanguageLevel)((int)Course.LanguageLevel + 1);
        var startDate = DateOnly.FromDateTime(SelectedDate!.Value);
        var newCourseDto = new CourseDisplayDto
        {
            Id = 0,
            TeacherId = Course.TeacherId,
            Language = Course.Language,
            LanguageLevel = nextLevel,
            DurationInWeeks = Course.DurationInWeeks,
            ClassDays = Course.ClassDays,
            StartDate = startDate,
            IsOnline = Course.IsOnline,
            MaxStudents = Course.MaxStudents,
            Status = CourseStatus.Scheduled,
            CreatedByDirector = Course.CreatedByDirector
        };
        _closureService.RescheduleFinishedCourse(newCourseDto);
    }
    
}