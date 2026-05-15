using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;

    public CourseService(ICourseRepository courseRepository, IExamSessionDbRepository? examSessionRepository = null, ITeacherRepository? teacherRepository = null,IEnrollmentRepository? enrollmentRepository = null)
    {
        _courseRepository = courseRepository;
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new EnrollmentDbRepository();
    }

    public List<Course> GetCoursesByTeacher(long teacherId)=> _courseRepository.GetByTeacherId(teacherId);
    
    public List<Course> GetAvailableCourses()
    {
        var allCourses = _courseRepository.GetAllCourses();
        var futureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        return allCourses.Where(course => course.Status == CourseStatus.Scheduled && course.StartDate >= futureDate && (course.MaxStudents == null || _courseRepository.GetEnrollmentCount(course.Id) < course.MaxStudents)).ToList();
    }

    private Course GetExistingCourse(long courseId)=>_courseRepository.GetById(courseId) ?? throw new CourseValidationException("Kurs nije pronađen");
    
    public Course? GetCourseById(long id) => _courseRepository.GetById(id);

    public long CreateCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents)
    {
        ValidateNewCourse(teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        ValidateTeacherScheduleConflict(teacherId, startDate, endDate, classDays);
        ValidateTeacherExamSessionConflict(teacherId, startDate, endDate, classDays);
        if (!isOnline) ValidateClassroomAvailability(startDate, endDate, classDays);
        
        var course = Course.CreateNew(teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents);
        long newId = _courseRepository.Insert(course);
        course.SetId(newId);
        return newId;
    }

    public int UpdateCourse(long courseId, long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents)
    {
        var courseFromDb = GetExistingCourse(courseId);
        ValidateCourseModificationTimeframe(courseFromDb);
        ValidateExistingCourse(courseFromDb);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        ValidateTeacherScheduleConflict(teacherId, startDate, endDate, classDays, excludeCourseId: courseId);
        ValidateTeacherExamSessionConflict(teacherId, startDate, endDate, classDays);
        if (!isOnline) ValidateClassroomAvailability(startDate, endDate, classDays, excludeCourseId: courseId);
        var updatedCourse = Course.LoadFromDatabase(courseId, teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents, courseFromDb.Status);
        return _courseRepository.Update(updatedCourse);

    }

    public int DeleteCourse(long courseId)
    {
        var course = GetExistingCourse(courseId);
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today)) throw new CourseValidationException("Nije moguće obrisati kurs koji je već počeo");
        return _courseRepository.Delete(courseId);

    }

    public int CancelCourse(long courseId)
    {
        var course = GetExistingCourse(courseId);
        ValidateCourseModificationTimeframe(course);
        return _courseRepository.Cancel(courseId);
    }

    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    
    public int UpdateClassroomCount(int classroomNumber)
    {
        if (classroomNumber <= 0) throw new CourseValidationException("Broj učionica mora biti pozitivan broj.");
        
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }

    public void ReplaceTeacher(long courseId, long newTeacherId)
    {
        var course = GetExistingCourse(courseId);
        var newTeacher = GetTeacher(newTeacherId);
        ValidateTeacherSuitability(newTeacher, course);
        _courseRepository.ReplaceTeacher(courseId, newTeacherId);
    }
    
    public void RequestCourseEnrollment(long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        
        //ValidateCourseIsAvailableForEnrollment(course);
        //ValidateStudentDoesNotHaveActiveCourse(studentId);
        //ValidateNoExistingActiveRequest(studentId, courseId);
        //ValidateCourseIsNotFull(course);
        _enrollmentRepository.RequestCourseEnrollment(studentId, courseId);
    }

    public void CancelEnrollmentRequest(long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        var status = _enrollmentRepository.GetEnrollmentStatus(studentId, courseId);
        //ValidateEnrollmentRequestIsPending(status);
        //ValidateCancellationIsAllowed(course.StartDate);
        _enrollmentRepository.CancelEnrollmentRequest(studentId, courseId);
    }
    
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        //ValidateTeacherIsOwner(course, teacherId);
        //ValidateEnrollmentRequestIsPending(studentId, courseId);
        //ValidateCourseIsNotFull(course);
        _enrollmentRepository.AcceptStudent(studentId, courseId);
        //_enrollmentRepository.RejectOverlappingRequests(studentId, course.StartDate, course.EndDate, courseId);
    }
    
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason)
    {
        var course = GetExistingCourse(courseId);
        
        //ValidateTeacherIsOwner(course, teacherId);
        //ValidateEnrollmentRequestIsPending(studentId, courseId);
        
        _enrollmentRepository.RejectStudent(studentId, courseId, reason);
    }
    
    public bool HasScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        var teacherCourses = _courseRepository.GetByTeacherId(teacherId);
        return teacherCourses.Any(course => course.Id != excludeCourseId && course.Status != CourseStatus.Cancelled && course.StartDate < endDate && course.StartDate.AddDays(course.DurationInWeeks * 7) > startDate && (course.ClassDays & days) != 0);
    }
    
    private Teacher GetTeacher(long teacherId)
    {
        var teacherRepository = new TeacherDbRepository();
        var teacher = teacherRepository.GetById(teacherId);
        return teacher ?? throw new CourseValidationException($"Predavač sa ID {teacherId} ne postoji");
    }
    private int CountOverlappingInPersonCourses(DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        var allCourses = _courseRepository.GetAllCourses();
        
        return allCourses.Count(course => course.Id != excludeCourseId && !course.IsOnline && course.Status != CourseStatus.Cancelled && course.StartDate < endDate && course.StartDate.AddDays(course.DurationInWeeks * 7) > startDate && (course.ClassDays & days) != 0
        );
    }
    
    private Student GetStudentById(long studentId)
    {
        var studentRepo = new StudentDbRepository();
        return studentRepo.GetById(studentId) ?? throw new CourseValidationException("Student nije pronađen.");
    }
    
    private bool IsCourseAvailable(Course course)
    {
        if (course.Status != CourseStatus.Scheduled) return false;
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7))) return false;
        int currentEnrollments = _courseRepository.GetEnrollmentCount(course.Id);
        if (course.MaxStudents.HasValue && currentEnrollments >= course.MaxStudents.Value) return false;
        return true;
    }
    
    public class CourseValidationException : Exception
    {
        public CourseValidationException(string message) : base(message) { }
    }

    private void ValidateNewCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents)
    {
        ValidateLanguage(language);
        ValidateDuration(durationInWeeks);
        ValidateClassDays(classDays);
        ValidateStartDate(startDate);
        ValidateStartDateOneWeekAway(startDate);
        ValidateMaxStudents(isOnline, maxStudents);
    }

    private void ValidateExistingCourse(Course course)
    {
        ValidateLanguage(course.Language);
        ValidateDuration(course.DurationInWeeks);
        ValidateClassDays(course.ClassDays);
        ValidateMaxStudents(course.IsOnline, course.MaxStudents);

    }

    private void ValidateClassroomAvailability(DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        int classroomCount = _courseRepository.GetTotalClassroomCount();
        int overlappingCourses = CountOverlappingInPersonCourses(startDate, endDate, days, excludeCourseId);
        if (overlappingCourses >= classroomCount) throw new CourseValidationException($"Nema dostupnih učionica. Svih {classroomCount}  učionica su okupirane u odabranom vremenskom intervalu.");
        
    }

    private void ValidateTeacherScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        bool hasConflict = HasScheduleConflict(teacherId, startDate, endDate, days, excludeCourseId);
        if (hasConflict) throw new CourseValidationException("Izabrani predavač već ima kurs ili ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
        
    }

    private void ValidateTeacherExamSessionConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days)
    {
        bool hasConflict = _examSessionRepository.GetByTeacherId(teacherId).Where(session => !session.IsCancelled()).Any(session =>
            {
                DateOnly examDate = DateOnly.FromDateTime(session.ExamDateTime);
                ClassDays examDay = MapDayToClassDay(session.ExamDateTime.DayOfWeek);
                return examDate >= startDate && examDate < endDate && (days & examDay) != 0;
            });
        if (hasConflict) throw new CourseValidationException("Izabrani predavač već ima ispit zakazan u odabranom vremenskom opsegu. Preklapanje nije moguće.");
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

    private static void ValidateCourseModificationTimeframe(Course course)
    {
        if (!course.CanBeUpdated) throw new CourseValidationException("Kurs ne može biti izmenjen i/ili otkazan 7 dana pre datuma početka kursa.");
        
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

    private void ValidateTeacherSuitability(Teacher teacher, Course course)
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

    private bool IsLevelSufficient(string teacherLevel, string requiredLevel)
    {
        var levels = new[] { "A1", "A2", "B1", "B2", "C1", "C2" };
        int teacherIndex = Array.IndexOf(levels, teacherLevel);
        int requiredIndex = Array.IndexOf(levels, requiredLevel);
        return teacherIndex >= requiredIndex;
    }
    
    
  
    
    
}
