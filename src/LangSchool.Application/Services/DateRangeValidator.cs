using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services;


public class DateRangeValidator
{
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    public DateRangeValidator(ICourseRepository courseRepository, IExamSessionDbRepository examSessionRepository) {
        _courseRepository = courseRepository;
        _examSessionRepository = examSessionRepository;
    }
    public bool HasCourseConflict(DateRangeDto range)
    {
        var teacherCourses = _courseRepository.GetByTeacherId(range.TeacherId);
        var tempCourse = CreateTempCourse(range);
        return teacherCourses.Any(course => tempCourse.OverlapsWith(course) && course.Id != range.ExcludeCourseId);
    }
    public bool HasExamConflict(DateRangeDto range)
    {
        var teacherExams = _examSessionRepository.GetByTeacherId(range.TeacherId);
        return teacherExams.Where(session => !session.IsCancelled()).Any(session => { DateOnly examDate = DateOnly.FromDateTime(session.ExamDateTime); ClassDays examDay = examDate.DayOfWeek.ToClassDays(); return examDate >= range.StartDate && examDate < range.EndDate && range.Days.Contains(examDay); });
    }
    public bool HasClassroomAvailability(DateRangeDto range)
    {
        int classroomCount = _courseRepository.GetTotalClassroomCount();
        var allCourses = _courseRepository.GetAllCourses();
        int overlappingCourses = CountOverlappingInPersonCourses(allCourses, range);
        return overlappingCourses < classroomCount;
    }
    public void ValidateTeacherAvailability(DateRangeDto range)
    {
        if (HasCourseConflict(range)) throw new CourseValidator.CourseValidationException("Izabrani predavač već ima kurs zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
        if (HasExamConflict(range)) throw new CourseValidator.CourseValidationException("Izabrani predavač već ima ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
    }

    public void ValidateClassroomAvailability(DateRangeDto range)
    {
        if (!HasClassroomAvailability(range))
        {
            int classroomCount = _courseRepository.GetTotalClassroomCount();
            throw new CourseValidator.CourseValidationException($"Nema dostupnih učionica. Svih {classroomCount} učionica su okupirane u odabranom vremenskom intervalu.");
        }
    }
    private static Course CreateTempCourse(DateRangeDto range)
    {
        int durationInWeeks = (range.EndDate.DayNumber - range.StartDate.DayNumber) / 7;
        if (durationInWeeks <= 0) durationInWeeks = 1;
        return Course.CreateNew(range.TeacherId, "", LanguageLevel.A1, durationInWeeks, range.Days, range.StartDate, true, null);
    }
    private static int CountOverlappingInPersonCourses(List<Course> allCourses, DateRangeDto range)
    {
        var tempCourse = CreateTempCourse(range);
        return allCourses.Count(course => course.Id != range.ExcludeCourseId && !course.IsOnline && course.Status != CourseStatus.Cancelled && tempCourse.OverlapsWith(course));
    }
}
