using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.Mappers;
using LangSchool.Application.Services.ServiceInterfaces;
namespace LangSchool.Application.Services;
public class CourseService : ICourseService {
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseCsvRepository _courseCsvRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly CourseValidator _validator;
    private readonly ICourseQueryService _courseQueryService;
    private readonly IExamSessionDbRepository _examSessionRepository;
    public CourseService(ICourseCsvRepository courseCsvRepository, ICourseRepository? courseRepository = null, ICourseQueryService?  courseQueryService=null, IExamSessionDbRepository? examSessionRepository = null, ITeacherRepository? teacherRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null) {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _courseCsvRepository = courseCsvRepository;
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _courseQueryService = courseQueryService ?? new CourseQueryService();
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        var dateRangeValidator = new DateRangeValidator(_courseRepository, _examSessionRepository);
        var teacherValidator = new TeacherValidator();
        _validator = new CourseValidator(_courseRepository, dateRangeValidator, teacherValidator);
        _courseCsvRepository.SynchronizeWithDatabase(_courseRepository.GetAllCourses());
    }
   
    public CourseDisplayDto CreateCourse(CourseInputDto dto) {
        var validationDto = new CourseValidationDto { Language = dto.Language, DurationInWeeks = dto.DurationInWeeks, ClassDays = dto.ClassDays, StartDate = dto.StartDate, IsOnline = dto.IsOnline, MaxStudents = dto.MaxStudents };
        _validator.ValidateNewCourse(validationDto);
        var endDate = dto.StartDate.AddDays(dto.DurationInWeeks * 7);
        var range = DateRangeDto.Create(dto.TeacherId, dto.StartDate, endDate, dto.ClassDays);
        _validator.ValidateTeacherAvailability(range);
        if (!dto.IsOnline) _validator.ValidateClassroomAvailability(range);
        var course = CourseMapper.ToDomain(dto);
        long newId = _courseRepository.Insert(course);
        course.SetId(newId);
        _courseCsvRepository.Insert(course);
        return CourseMapper.ToDisplayDto(course);
    }
    public CourseDisplayDto UpdateCourse(CourseInputDto dto) {
        var courseFromDb = _courseQueryService.GetExistingCourse(dto.Id.Value);
        if (courseFromDb == null) throw new CourseValidator.CourseValidationException("Kurs nije pronađen");
        _validator.ValidateCourseModificationTimeframe(courseFromDb);
        _validator.ValidateExistingCourse(courseFromDb);
        var endDate = dto.StartDate.AddDays(dto.DurationInWeeks * 7);
        var range = DateRangeDto.Create(dto.TeacherId, dto.StartDate, endDate, dto.ClassDays, dto.Id.Value);
        _validator.ValidateTeacherAvailability(range);
        if (!dto.IsOnline) _validator.ValidateClassroomAvailability(range);
        var updatedCourse = CourseMapper.ToDomain(dto, courseFromDb.Status);
        _courseCsvRepository.Update(updatedCourse);
        _courseRepository.Update(updatedCourse);
        return CourseMapper.ToDisplayDto(updatedCourse);
    }
    public int DeleteCourse(long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today)) throw new CourseValidator.CourseValidationException("Nije moguće obrisati kurs koji je već počeo");
        _courseCsvRepository.Delete(courseId);
        return _courseRepository.Delete(courseId);
    }
    public int CancelCourse(long courseId) {
        var course = _courseQueryService.GetExistingCourse(courseId);
        _validator.ValidateCourseModificationTimeframe(course);
        _courseCsvRepository.Cancel(courseId);
        return _courseRepository.Cancel(courseId);
    }
}
