using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.Mappers;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class CourseQueryService : ICourseQueryService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;

    public CourseQueryService(ICourseRepository? courseRepository = null, ITeacherRepository? teacherRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
    }
    public List<CourseDisplayDto> GetCoursesByTeacher(long teacherId) {
        var courses = _courseRepository.GetByTeacherId(teacherId);
        return courses.Select(course => CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(course.TeacherId))).ToList();
    }
    public List<CourseDisplayDto> GetAvailableCourses() {
        var allCourses = _courseRepository.GetAllCourses();
        var futureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var availableCourses = allCourses.Where(course => course.Status == CourseStatus.Scheduled && course.StartDate >= futureDate && (course.MaxStudents == null || _courseRepository.GetEnrollmentCount(course.Id) < course.MaxStudents)).ToList();
        return availableCourses.Select(course => CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(course.TeacherId))).ToList();
    }
    public List<CourseDisplayDto> GetAllCourses(CourseFilterDto? filter = null) {
        var courses = _courseRepository.GetAllCourses();
        var filtered = ApplyFilters(courses, filter);
        return filtered.Select(course => CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(course.TeacherId))).ToList();
    }
    public CourseDisplayDto GetExistingCourse(long courseId) {
        var course = _courseRepository.GetById(courseId);
        if (course == null) throw new CourseValidator.CourseValidationException("Kurs nije pronadjen.");
        return CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(course.TeacherId));
    }
    public CourseDisplayDto? GetCourseById(long id) {
        var course = _courseRepository.GetById(id);
        if (course == null) return null;
        return CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(id), GetTeacherName(course.TeacherId));
    } 
    public List<CourseDisplayDto> GetClosingCourses(long userId) {
        var allCourses = _courseRepository.GetAllCourses();
        var closingCourses = allCourses.Where(c => c.Status == CourseStatus.Closing && c.TeacherId == userId).ToList();
        return closingCourses.Select(course => CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(userId))).ToList();
    }
    private string GetTeacherName(long teacherId) {
        var teacher = _teacherRepository.GetById(teacherId);
        return teacher != null ? $"{teacher.Name} {teacher.Surname}" : "";
    }
    private static IEnumerable<Course> ApplyFilters(IEnumerable<Course> courses, CourseFilterDto? filter) {
        if (filter == null) return courses;
        var query = courses;
        if (!string.IsNullOrWhiteSpace(filter.Language)) query = query.Where(c => c.Language.Contains(filter.Language, StringComparison.OrdinalIgnoreCase));
        if (filter.LanguageLevel.HasValue) query = query.Where(c => c.LanguageLevel == filter.LanguageLevel.Value);
        if (filter.StartDateFrom.HasValue) query = query.Where(c => c.StartDate >= filter.StartDateFrom.Value);
        if (filter.StartDateTo.HasValue) query = query.Where(c => c.StartDate <= filter.StartDateTo.Value);
        if (filter.DurationInWeeks.HasValue) query = query.Where(c => c.DurationInWeeks == filter.DurationInWeeks.Value);
        if (filter.IsOnline.HasValue) query = query.Where(c => c.IsOnline == filter.IsOnline.Value);
        if (filter.Status.HasValue) query = query.Where(c => c.Status == filter.Status.Value);
        if (filter.TeacherId.HasValue) query = query.Where(c => c.TeacherId == filter.TeacherId.Value);
        return query;
    }
}