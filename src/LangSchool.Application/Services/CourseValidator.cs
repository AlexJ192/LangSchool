using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services;

public class CourseValidator
{
    private readonly ICourseRepository _courseRepository;
    private readonly TeacherValidator _teacherValidator;
    private readonly DateRangeValidator _dateRangeValidator;

    public CourseValidator(
        ICourseRepository courseRepository,
        DateRangeValidator dateRangeValidator,TeacherValidator teacherValidator)
    {
        _courseRepository = courseRepository;
        _dateRangeValidator = dateRangeValidator;
        _teacherValidator = teacherValidator;
    }
    public void ValidateNewCourse(CourseValidationDto dto)
    {
        ValidateLanguage(dto.Language);
        ValidateDuration(dto.DurationInWeeks);
        ValidateClassDays(dto.ClassDays);
        ValidateStartDate(dto.StartDate);
        ValidateStartDateOneWeekAway(dto.StartDate);
        ValidateMaxStudents(dto.IsOnline,dto.MaxStudents);
    }
    public void ValidateExistingCourse(CourseDisplayDto course)
    {
        ValidateLanguage(course.Language);
        ValidateDuration(course.DurationInWeeks);
        ValidateClassDays(course.ClassDays);
        ValidateMaxStudents(course.IsOnline, course.MaxStudents);

    }
    public void ValidateCourseModificationTimeframe(CourseDisplayDto course)
    {
        if (!course.CanBeUpdated) throw new CourseValidationException("Kurs ne može biti izmenjen i/ili otkazan 7 dana pre datuma početka kursa.");
        
    }
    public void ValidateClassroomAvailability(DateRangeDto range)
    {
        _dateRangeValidator.ValidateClassroomAvailability(range);
    }
    public void ValidateTeacherAvailability(DateRangeDto range)
    {
        _dateRangeValidator.ValidateTeacherAvailability(range);
    }
    public void ValidateTeacherSuitability(Teacher teacher, CourseDisplayDto course)
    {
        _teacherValidator.ValidateTeacherSuitability(teacher, course);
    }
    public bool HasScheduleConflict(DateRangeDto range)
    {
        return _dateRangeValidator.HasCourseConflict(range);
    }
    public void ValidateCourseIsAvailableForEnrollment(CourseDisplayDto course)
    {
        if (course.Status != CourseStatus.Scheduled) throw new CourseValidationException("Kurs nije dostupan za prijavu.");
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7))) throw new CourseValidationException("Prijava na kurs je moguća samo najmanje 7 dana pre početka kursa.");
    }
    public void ValidateStudentDoesNotHaveActiveCourse(ICourseEnrollmentRepository enrollmentRepository, long studentId)
    {
        if (enrollmentRepository.HasActiveCourseEnrollment(studentId)) throw new CourseValidationException("Već ste prijavljeni na aktivan kurs. Ne možete se prijaviti na novi kurs dok ne završite trenutni.");
    }
    public void ValidateNoExistingActiveRequest(ICourseEnrollmentRepository enrollmentRepository, long studentId, long courseId)
    {
        var status = enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        if (status == CourseEnrollmentStatus.Pending) throw new CourseValidationException("Već ste poslali zahtev za ovaj kurs.");
        if (status == CourseEnrollmentStatus.Accepted) throw new CourseValidationException("Već ste prihvaćeni na ovaj kurs.");
    }
    public void ValidateCourseIsNotFull(CourseDisplayDto course)
    {
        if (course.MaxStudents.HasValue && course.CurrentEnrollments >= course.MaxStudents.Value) throw new CourseValidationException("Kurs je već popunjen.");
    }
    public void ValidateEnrollmentRequestIsPending(ICourseEnrollmentRepository enrollmentRepository, long studentId, long courseId)
    {
        var status = enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        if (status != CourseEnrollmentStatus.Pending) throw new CourseValidationException("Zahtev nije na čekanju ili ne postoji.");
    }
    public void ValidateCancellationIsAllowed(CourseDisplayDto course)
    {
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7))) throw new CourseValidationException("Ne možete otkazati zahtev manje od 7 dana pre početka kursa.");
    }
    public void ValidateTeacherIsOwner(CourseDisplayDto course, long teacherId)
    {
        _teacherValidator.ValidateIsOwner(course, teacherId);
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
    public class CourseValidationException : Exception
    {
        public CourseValidationException(string message) : base(message) { }
    }
}