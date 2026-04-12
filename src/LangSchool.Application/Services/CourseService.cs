using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository) {
        _courseRepository = courseRepository;
    }
    public List<Course> FindCourseByTeacher(long teacherId) {
        return _courseRepository.FindByTeacherId(teacherId);
    }
    private Course FindExistingCourse(long courseId) {
        return _courseRepository.FindById(courseId) ?? throw new CourseValidationException("Course was not found");
    }

    public long CreateCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents) {
        ValidateNewCourse(teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        ValidateTeacherScheduleConflict(teacherId,startDate,endDate,classDays);
        if (!isOnline) {
            ValidateClassroomAvailability(startDate,endDate,classDays);
        }
        var course = Course.CreateNew(teacherId, language, languageLevel, durationInWeeks, classDays, startDate,
            isOnline, maxStudents);
        long newId = _courseRepository.Insert(course);
        course.SetId(newId);
        return newId;
    }
    public void UpdateCourse(long courseId, long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents) {
        var courseFromDb = FindExistingCourse(courseId);
        ValidateCourseModificationTimeframe(courseFromDb);
        ValidateExistingCourse(courseFromDb);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        ValidateTeacherScheduleConflict(teacherId,startDate, endDate, classDays,excludeCourseId:courseId);
        if (!isOnline) {
            ValidateClassroomAvailability(startDate,endDate,classDays,excludeCourseId:courseId);
        }
        var updatedCourse = Course.LoadFromDatabase(courseId, teacherId, language, languageLevel, durationInWeeks,
            classDays, startDate, isOnline, maxStudents, courseFromDb.Status);
        _courseRepository.Update(updatedCourse);

    }
    public bool DeleteCourse(long courseId) {
        var course=FindExistingCourse(courseId);
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today)) {
            throw new CourseValidationException("Cannot delete a course that has already started");
        }
        return _courseRepository.Delete(courseId);
        
    }
    public void CancelCourse(long courseId) {
        var course = FindExistingCourse(courseId);
        ValidateCourseModificationTimeframe(course);
        _courseRepository.Cancel(courseId);
    }
    public class CourseValidationException : Exception {
        public CourseValidationException(string message) : base(message) {}
    }
    private void ValidateNewCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents) {
        ValidateLanguage(language);
        ValidateDuration(durationInWeeks);
        ValidateClassDays(classDays);
        ValidateStartDate(startDate);
        ValidateStartDateOneWeekAway(startDate);
        ValidateMaxStudents(isOnline, maxStudents);
    }
    
    private void ValidateExistingCourse(Course course) {
        ValidateLanguage(course.Language);
        ValidateDuration(course.DurationInWeeks);
        ValidateClassDays(course.ClassDays);
        ValidateMaxStudents(course.IsOnline, course.MaxStudents);
        
    }
    
    private void ValidateClassroomAvailability(DateOnly startDate, DateOnly endDate,ClassDays days, long excludeCourseId = 0) {
        int classroomCount = _courseRepository.GetTotalClassroomCount();
        int overlappingCourses =
            _courseRepository.CountOverlappingInPersonCourses(startDate, endDate, days, excludeCourseId);
        if (overlappingCourses >= classroomCount) {
            throw new CourseValidationException($"No available classrooms. All {classroomCount}  classrooms are occupied for chosen date interval.");
        }
    }

    private void ValidateTeacherScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days,long excludeCourseId = 0) {
        bool hasConflict = _courseRepository.HasScheduleConflict(teacherId, startDate, endDate, days, excludeCourseId);
        if (hasConflict) {
            throw new CourseValidationException("Chosen teacher already has an active course or and exam session that overlaps with the chosen timeframe.");
        }
    }

    private static void ValidateCourseModificationTimeframe(Course course) {
        if (!course.CanBeUpdated) {
            throw new CourseValidationException("Course cannot be modified nor canceled 7 days before the start date.");
        }
    }

    private static void ValidateStartDateOneWeekAway(DateOnly startDate) {
        var oneWeekFromToday=DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        if (startDate <= oneWeekFromToday) {
            throw new CourseValidationException("Course must be created or modified 7 days before the starting date.");
        }
    }

    private static void ValidateLanguage(string language) {
        if (string.IsNullOrWhiteSpace(language)) {
            throw new CourseValidationException("Language cannot be null or empty.");
        }
    }

    private static void ValidateDuration(int durationInWeeks) {
        if (durationInWeeks <= 0) {
            throw new CourseValidationException("Duration must be a positive number of weeks.");
        }
    }

    private static void ValidateClassDays(ClassDays days) {
        if (days == ClassDays.None) {
            throw new CourseValidationException("At least one day of the week must be chosen for a course to be held on");
        }
    }

    private static void ValidateStartDate(DateOnly startDate) {
        if (startDate <= DateOnly.FromDateTime(DateTime.Today)) {
            throw new CourseValidationException("Start date cannot be in the past.");
        }
    }

    private static void ValidateMaxStudents(bool isOnline, int? maxStudents) {
        if (!isOnline && (maxStudents == null || maxStudents <= 0)) {
            throw new CourseValidationException("For in person classes it is required to give a positive maximum number of students");
        }
    }

   
}