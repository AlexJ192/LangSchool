using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.Mappers;
using LangSchool.Application.Services.ServiceInterfaces;
namespace LangSchool.Application.Services;
public class CourseService : ICourseService {
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly CourseValidator _validator;
    public CourseService(ICourseRepository? courseRepository = null, IExamSessionDbRepository? examSessionRepository = null, ITeacherRepository? teacherRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null) {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        var _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        var dateRangeValidator = new DateRangeValidator(_courseRepository, _examSessionRepository);
        var teacherValidator = new TeacherValidator();
        _validator = new CourseValidator(_courseRepository, dateRangeValidator, teacherValidator);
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
        return CourseMapper.ToDisplayDto(course);
    }
    public CourseDisplayDto UpdateCourse(CourseInputDto dto) {
        var courseFromDb = GetExistingCourse(dto.Id.Value);
        if (courseFromDb == null) throw new CourseValidator.CourseValidationException("Kurs nije pronađen");
        _validator.ValidateCourseModificationTimeframe(courseFromDb);
        _validator.ValidateExistingCourse(courseFromDb);
        var endDate = dto.StartDate.AddDays(dto.DurationInWeeks * 7);
        var range = DateRangeDto.Create(dto.TeacherId, dto.StartDate, endDate, dto.ClassDays, dto.Id.Value);
        _validator.ValidateTeacherAvailability(range);
        if (!dto.IsOnline) _validator.ValidateClassroomAvailability(range);
        var updatedCourse = CourseMapper.ToDomain(dto, courseFromDb.Status);
        _courseRepository.Update(updatedCourse);
        return CourseMapper.ToDisplayDto(updatedCourse);
    }
    public int DeleteCourse(long courseId) {
        var course = GetExistingCourse(courseId);
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today)) throw new CourseValidator.CourseValidationException("Nije moguće obrisati kurs koji je već počeo");
        return _courseRepository.Delete(courseId);

    }
    public int CancelCourse(long courseId) {
        var course = GetExistingCourse(courseId);
        _validator.ValidateCourseModificationTimeframe(course);
        return _courseRepository.Cancel(courseId);
    }
    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    public int UpdateClassroomCount(int classroomNumber) {
        if (classroomNumber <= 0) throw new CourseValidator.CourseValidationException("Broj učionica mora biti pozitivan broj.");
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }
    public void ReplaceTeacher(long courseId, long newTeacherId) {
        var course = GetExistingCourse(courseId);
        var newTeacher = GetTeacher(newTeacherId);
        _validator.ValidateTeacherSuitability(newTeacher, course);
        _courseRepository.ReplaceTeacher(courseId, newTeacherId);
    }
    public void UndoTeacher(long courseId) {
        var course = GetExistingCourse(courseId);
        _courseRepository.UndoTeacher(courseId);
    }
    public void RequestCourseEnrollment(long studentId, long courseId) {
        var course = GetExistingCourse(courseId);
        _validator.ValidateCourseIsAvailableForEnrollment(course); 
        _validator.ValidateStudentDoesNotHaveActiveCourse(_enrollmentRepository,studentId);
        _validator.ValidateNoExistingActiveRequest(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.RequestCourseEnrollment(studentId, courseId);
    }
    public void CancelEnrollmentRequest(long studentId, long courseId) {
        var course = GetExistingCourse(courseId);
        var status = _enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCancellationIsAllowed(course);
        _enrollmentRepository.CancelCourseEnrollmentRequest(studentId, courseId);
    }
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId) {
        var course = GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(course);
        _enrollmentRepository.AcceptCourseEnrollment(studentId, courseId);
        _enrollmentRepository.RejectOverlappingCourseEnrollmentRequests(studentId, course.StartDate, course.EndDate, courseId);
    }
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason) {
        var course = GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _enrollmentRepository.RejectCourseEnrollment(studentId, courseId, reason);
    }
    private Teacher GetTeacher(long teacherId) {
        var teacherRepository = new TeacherDbRepository();
        var teacher = teacherRepository.GetById(teacherId);
        return teacher ?? throw new CourseValidator.CourseValidationException($"Predavač sa ID {teacherId} ne postoji");
    }
    public List<CourseDisplayDto> GetClosingCourses(long userId) {
        var allCourses = _courseRepository.GetAllCourses();
        var closingCourses = allCourses.Where(c => c.Status == CourseStatus.Closing && c.TeacherId == userId).ToList();
        return closingCourses.Select(course => CourseMapper.ToDisplayDto(course, _courseRepository.GetEnrollmentCount(course.Id), GetTeacherName(userId))).ToList();
    }
    public void FinishCourse(long courseId)=>_courseRepository.FinishCourse(courseId);
    public long RescheduleFinishedCourse(CourseDisplayDto dto) {
        var existingCourse = _courseRepository.GetById(dto.Id);
        if (existingCourse == null) throw new CourseValidator.CourseValidationException("Kurs nije pronađen");
        var endDate = existingCourse.StartDate.AddDays(existingCourse.DurationInWeeks * 7);
        var range = DateRangeDto.Create(existingCourse.TeacherId, existingCourse.StartDate, endDate, existingCourse.ClassDays);
        _validator.ValidateTeacherAvailability(range);
        if (!existingCourse.IsOnline) _validator.ValidateClassroomAvailability(range);
        long newId = _courseRepository.Insert(existingCourse);
        existingCourse.SetId(newId);
        return newId;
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
