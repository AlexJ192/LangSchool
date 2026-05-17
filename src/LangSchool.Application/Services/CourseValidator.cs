using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseValidator
{
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly ITeacherRepository _teacherRepository;

    public CourseValidator(
        ICourseRepository courseRepository,
        IExamSessionDbRepository? examSessionRepository = null,
        ITeacherRepository? teacherRepository = null)
    {
        _courseRepository = courseRepository;
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
    }
    
    public void ValidateNewCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents)
    {
        ValidateLanguage(language);
        ValidateDuration(durationInWeeks);
        ValidateClassDays(classDays);
        ValidateStartDate(startDate);
        ValidateStartDateOneWeekAway(startDate);
        ValidateMaxStudents(isOnline, maxStudents);
    }

    public void ValidateExistingCourse(Course course)
    {
        ValidateLanguage(course.Language);
        ValidateDuration(course.DurationInWeeks);
        ValidateClassDays(course.ClassDays);
        ValidateMaxStudents(course.IsOnline, course.MaxStudents);

    }
    
    public void ValidateCourseModificationTimeframe(Course course)
    {
        if (!course.CanBeUpdated) throw new CourseValidationException("Kurs ne može biti izmenjen i/ili otkazan 7 dana pre datuma početka kursa.");
        
    }
    
    public void ValidateTeacherScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        bool hasConflict = HasScheduleConflict(teacherId, startDate, endDate, days, excludeCourseId);
        if (hasConflict) throw new CourseValidationException("Izabrani predavač već ima kurs ili ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
        
    }

    public void ValidateTeacherExamSessionConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days)
    {
        bool hasConflict = _examSessionRepository.GetByTeacherId(teacherId).Where(session => !session.IsCancelled()).Any(session =>
        {
            DateOnly examDate = DateOnly.FromDateTime(session.ExamDateTime);
            ClassDays examDay = MapDayToClassDay(session.ExamDateTime.DayOfWeek);
            return examDate >= startDate && examDate < endDate && (days & examDay) != 0;
        });
        if (hasConflict) throw new CourseValidationException("Izabrani predavač već ima ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
    }
    
    public void ValidateClassroomAvailability(DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        int classroomCount = _courseRepository.GetTotalClassroomCount();
        var allCourses = _courseRepository.GetAllCourses();
        int overlappingCourses = CountOverlappingInPersonCourses(allCourses, startDate, endDate, days, excludeCourseId);
        if (overlappingCourses >= classroomCount) 
            throw new CourseValidationException($"Nema dostupnih učionica. Svih {classroomCount} učionica su okupirane u odabranom vremenskom intervalu.");
    }
    
    public void ValidateTeacherSuitability(Teacher teacher, Course course)
    {
        List<string> teacherLanguages = teacher.Language.Split(',').Select(l => l.Trim()).ToList();
        List<string> teacherLevels = teacher.LanguageLevel.Split(',').Select(l => l.Trim().ToUpper()).ToList();

        string courseLanguage = course.Language;
        string courseLevel = course.LanguageLevel.ToString();

        for (int i = 0; i < teacherLanguages.Count && i < teacherLevels.Count; i++)
        {
            if (teacherLanguages[i].Equals(courseLanguage, StringComparison.OrdinalIgnoreCase))
            {
                if (IsLevelSufficient(teacherLevels[i], courseLevel)) return;
                
            }
        }
        throw new CourseValidationException($"Predavač {teacher.Name} {teacher.Surname} ne može predavati kurs {course.Language} {course.LanguageLevel}! Proverite jezik i nivo.");
    }
    
    public bool HasScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        var teacherCourses = _courseRepository.GetByTeacherId(teacherId);
        return teacherCourses.Any(course => course.Id != excludeCourseId && course.Status != CourseStatus.Cancelled && course.StartDate < endDate && course.StartDate.AddDays(course.DurationInWeeks * 7) > startDate && (course.ClassDays & days) != 0);
    }
    
    public int CountOverlappingInPersonCourses(List<Course> allCourses, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        return allCourses.Count(course => course.Id != excludeCourseId && !course.IsOnline && course.Status != CourseStatus.Cancelled && course.StartDate < endDate && course.StartDate.AddDays(course.DurationInWeeks * 7) > startDate && (course.ClassDays & days) != 0);
    }
    public void ValidateCourseIsAvailableForEnrollment(Course course)
    {
        if (course.Status != CourseStatus.Scheduled)
            throw new CourseValidationException("Kurs nije dostupan za prijavu.");
    
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7)))
            throw new CourseValidationException("Prijava na kurs je moguća samo najmanje 7 dana pre početka kursa.");
    }
    public void ValidateStudentDoesNotHaveActiveCourse(ICourseEnrollmentRepository enrollmentRepository, long studentId)
    {
        if (enrollmentRepository.HasActiveCourseEnrollment(studentId))
            throw new CourseValidationException("Već ste prijavljeni na aktivan kurs. Ne možete se prijaviti na novi kurs dok ne završite trenutni.");
    }
    public void ValidateNoExistingActiveRequest(ICourseEnrollmentRepository enrollmentRepository, long studentId, long courseId)
    {
        var status = enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
    
        if (status == CourseEnrollmentStatus.Pending)
            throw new CourseValidationException("Već ste poslali zahtev za ovaj kurs.");
    
        if (status == CourseEnrollmentStatus.Accepted)
            throw new CourseValidationException("Već ste prihvaćeni na ovaj kurs.");
    }
    public void ValidateCourseIsNotFull(ICourseRepository courseRepository, Course course)
    {
        int currentEnrollments = courseRepository.GetEnrollmentCount(course.Id);
    
        if (course.MaxStudents.HasValue && currentEnrollments >= course.MaxStudents.Value)
            throw new CourseValidationException("Kurs je već popunjen.");
    }
    public void ValidateEnrollmentRequestIsPending(ICourseEnrollmentRepository enrollmentRepository, long studentId, long courseId)
    {
        var status = enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
    
        if (status != CourseEnrollmentStatus.Pending)
            throw new CourseValidationException("Zahtev nije na čekanju ili ne postoji.");
    }
    public void ValidateCancellationIsAllowed(DateOnly startDate)
    {
        if (startDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7)))
            throw new CourseValidationException("Ne možete otkazati zahtev manje od 7 dana pre početka kursa.");
    }

    public void ValidateTeacherIsOwner(Course course, long teacherId)
    {
        if (course.TeacherId != teacherId)
            throw new CourseValidationException("Ne možete da upravljate prijavama na ovaj kurs.");
    }
    private static void ValidateStartDateOneWeekAway(DateOnly startDate)
    {
        var oneWeekFromToday = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        if (startDate <= oneWeekFromToday) throw new CourseValidationException("Kurs mora biti kreiran i/ili izmenjen 7 dana pre datuma početka kursa.");
        
    }

    private static void ValidateLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language)) throw new CourseValidationException("Neophodno je popuniti polje za strani jezik.");
        
    }

    private static void ValidateDuration(int durationInWeeks)
    {
        if (durationInWeeks <= 0) throw new CourseValidationException("Trajanje kursa mora biti pozitivan broj u nedeljama.");
        
    }

    private static void ValidateClassDays(ClassDays days)
    {
        if (days == ClassDays.None) throw new CourseValidationException("Neophodno je izabrati jedan dan u nedelji za održavanje kursa.");
        
    }

    private static void ValidateStartDate(DateOnly startDate)
    {
        if (startDate <= DateOnly.FromDateTime(DateTime.Today)) throw new CourseValidationException("Datum početka kursa ne može biti u prošlosti");
        
    }

    private static void ValidateMaxStudents(bool isOnline, int? maxStudents)
    {
        if (!isOnline && (maxStudents == null || maxStudents <= 0)) throw new CourseValidationException("Neophodno je navesti maksimalan broj učenika koji mogu prisustvovati času uživo.");
        
    }
    
    private bool IsLevelSufficient(string teacherLevel, string requiredLevel)
    {
        var levels = new[] { "A1", "A2", "B1", "B2", "C1", "C2" };
        int teacherIndex = Array.IndexOf(levels, teacherLevel);
        int requiredIndex = Array.IndexOf(levels, requiredLevel);
        return teacherIndex >= requiredIndex;
    }

    private static ClassDays MapDayToClassDay(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => ClassDays.Monday,
        DayOfWeek.Tuesday => ClassDays.Tuesday,
        DayOfWeek.Wednesday => ClassDays.Wednesday,
        DayOfWeek.Thursday => ClassDays.Thursday,
        DayOfWeek.Friday => ClassDays.Friday,
        DayOfWeek.Saturday => ClassDays.Saturday,
        DayOfWeek.Sunday => ClassDays.Sunday,
        _ => ClassDays.None
    };
    
    
    public class CourseValidationException : Exception
    {
        public CourseValidationException(string message) : base(message) { }
    }
    
    
    
}
