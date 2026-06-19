using LangSchool.Application.Database.Repositories;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class CourseClosureService : ICourseClosureService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseCsvRepository _courseCsvRepository;
    private readonly ICourseQueryService _courseQueryService;
    private readonly CourseValidator _validator;

    public CourseClosureService(ICourseCsvRepository courseCsvRepository, ICourseRepository? courseRepository = null, ICourseQueryService? courseQueryService = null, IExamSessionDbRepository? examSessionRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _courseCsvRepository = courseCsvRepository;
        _courseQueryService = courseQueryService ?? new CourseQueryService();
        var dateRangeValidator = new DateRangeValidator(_courseRepository, examSessionRepository ?? new ExamSessionDbRepository());
        var teacherValidator = new TeacherValidator();
        _validator = new CourseValidator(_courseRepository, dateRangeValidator, teacherValidator);
    }

    public void FinishCourse(long courseId)
    {
        _courseRepository.FinishCourse(courseId);
        _courseCsvRepository.FinishCourse(courseId);
    }
    public long RescheduleFinishedCourse(CourseDisplayDto dto) {
        var existingCourse = _courseRepository.GetById(dto.Id);
        if (existingCourse == null) throw new CourseValidator.CourseValidationException("Kurs nije pronađen");
        var endDate = existingCourse.StartDate.AddDays(existingCourse.DurationInWeeks * 7);
        var range = DateRangeDto.Create(existingCourse.TeacherId, existingCourse.StartDate, endDate, existingCourse.ClassDays);
        _validator.ValidateTeacherAvailability(range);
        if (!existingCourse.IsOnline) _validator.ValidateClassroomAvailability(range);
        long newId = _courseRepository.Insert(existingCourse);
        _courseCsvRepository.Insert(existingCourse);
        existingCourse.SetId(newId);
        return newId;
    }
    
}