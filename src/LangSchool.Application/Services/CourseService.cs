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
        return _courseRepository.FindById(courseId) ?? throw new CourseValidationException("Kurs nije pronađen");
    }
    
    public Course? FindCourseById(long id)=>  _courseRepository.FindById(id);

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
            throw new CourseValidationException("Nije moguće obrisati kurs koji je već počeo");
        }
        return _courseRepository.Delete(courseId);
        
    }
    public void CancelCourse(long courseId) {
        var course = FindExistingCourse(courseId);
        ValidateCourseModificationTimeframe(course);
        _courseRepository.Cancel(courseId);
    }
    
    public void ReplaceTeacher(long courseId, long teacherId)
    {
        var course = FindCourseById(courseId);
        if(course == null)
            throw new CourseValidationException("Kurs nije pronadjen!");
        
        var teacherRepository = new TeacherDbRepository();
        var newTeacher = teacherRepository.GetById(teacherId);
        
        if (newTeacher == null)
            throw new CourseValidationException($"Predavac sa ID {teacherId} ne postoji!");
    
        if (newTeacher.Language != course.Language)
            throw new CourseValidationException($"Novi predavac predaje {newTeacher.Language}, a kurs je {course.Language}!");
    
        if (newTeacher.LanguageLevel < course.LanguageLevel)
            throw new CourseValidationException($"Novi predavac ima nivo {newTeacher.LanguageLevel}, a kurs zahteva {course.LanguageLevel}!");
        
        _courseRepository.ReplaceTeacher(courseId, teacherId);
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
            throw new CourseValidationException($"Nema dostupnih učionica. Svih {classroomCount}  učionica su okupirane u odabranom vremenskom intervalu.");
        }
    }

    private void ValidateTeacherScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days,long excludeCourseId = 0) {
        bool hasConflict = _courseRepository.HasScheduleConflict(teacherId, startDate, endDate, days, excludeCourseId);
        if (hasConflict) {
            throw new CourseValidationException("Izabrani predavač već ima kurs ili ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
        }
    }

    private static void ValidateCourseModificationTimeframe(Course course) {
        if (!course.CanBeUpdated) {
            throw new CourseValidationException("Kurs ne može biti izmenjen i/ili otkazan 7 dana pre datuma početka kursa.");
        }
    }

    private static void ValidateStartDateOneWeekAway(DateOnly startDate) {
        var oneWeekFromToday=DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        if (startDate <= oneWeekFromToday) {
            throw new CourseValidationException("Kurs mora biti kreiran i/ili izmenjen 7 dana pre datuma početka kursa.");
        }
    }

    private static void ValidateLanguage(string language) {
        if (string.IsNullOrWhiteSpace(language)) {
            throw new CourseValidationException("Neophodno je popuniti polje za strani jezik.");
        }
    }

    private static void ValidateDuration(int durationInWeeks) {
        if (durationInWeeks <= 0) {
            throw new CourseValidationException("Trajanje kursa mora biti pozitivan broj u nedeljama.");
        }
    }

    private static void ValidateClassDays(ClassDays days) {
        if (days == ClassDays.None) {
            throw new CourseValidationException("Neophodno je izabrati jedan dan u nedelji za održavanje kursa.");
        }
    }

    private static void ValidateStartDate(DateOnly startDate) {
        if (startDate <= DateOnly.FromDateTime(DateTime.Today)) {
            throw new CourseValidationException("Datum početka kursa ne može biti u prošlosti");
        }
    }

    private static void ValidateMaxStudents(bool isOnline, int? maxStudents) {
        if (!isOnline && (maxStudents == null || maxStudents <= 0)) {
            throw new CourseValidationException("Neophodno je navesti maksimalan broj učenika koji mogu prisustvovati času uživo.");
        }
    }

   
}