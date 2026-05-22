using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class CourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly CourseValidator _validator;

    public CourseService(ICourseRepository? courseRepository = null, IExamSessionDbRepository? examSessionRepository = null, ITeacherRepository? teacherRepository = null, ICourseEnrollmentRepository? enrollmentRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
        _enrollmentRepository = enrollmentRepository ?? new CourseEnrollmentDbRepository();
        _validator = new CourseValidator(courseRepository, examSessionRepository, teacherRepository);
    }

    public List<Course> GetCoursesByTeacher(long teacherId)=> _courseRepository.GetByTeacherId(teacherId);
    
    public List<Course> GetAvailableCourses()
    {
        var allCourses = _courseRepository.GetAllCourses();
        var futureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        return allCourses.Where(course => course.Status == CourseStatus.Scheduled && course.StartDate >= futureDate && (course.MaxStudents == null || _courseRepository.GetEnrollmentCount(course.Id) < course.MaxStudents)).ToList();
    }
    
    public List<Course> GetAllCourses()=> _courseRepository.GetAllCourses();
    

    public Course GetExistingCourse(long courseId)=>_courseRepository.GetById(courseId) ?? throw new CourseValidator.CourseValidationException("Kurs nije pronađen");
    
    public Course? GetCourseById(long id) => _courseRepository.GetById(id);

    public long CreateCourse(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents, bool directorCreated = false)
    {
        _validator.ValidateNewCourse(teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        _validator.ValidateTeacherScheduleConflict(teacherId, startDate, endDate, classDays);
        _validator.ValidateTeacherExamSessionConflict(teacherId, startDate, endDate, classDays);
        if (!isOnline) _validator.ValidateClassroomAvailability(startDate, endDate, classDays);
        
        var course = Course.CreateNew(teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents, directorCreated);
        long newId = _courseRepository.Insert(course);
        course.SetId(newId);
        return newId;
    }

    public int UpdateCourse(long courseId, long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents)
    {
        var courseFromDb = GetExistingCourse(courseId);
        _validator.ValidateCourseModificationTimeframe(courseFromDb);
        _validator.ValidateExistingCourse(courseFromDb);
        var endDate = startDate.AddDays(durationInWeeks * 7);
        _validator.ValidateTeacherScheduleConflict(teacherId, startDate, endDate, classDays, excludeCourseId: courseId);
        _validator.ValidateTeacherExamSessionConflict(teacherId, startDate, endDate, classDays);
        if (!isOnline) _validator.ValidateClassroomAvailability(startDate, endDate, classDays, excludeCourseId: courseId);
        var updatedCourse = Course.LoadFromDatabase(courseId, teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents, courseFromDb.Status);
        return _courseRepository.Update(updatedCourse);

    }
    public int DeleteCourse(long courseId)
    {
        var course = GetExistingCourse(courseId);
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today)) throw new CourseValidator.CourseValidationException("Nije moguće obrisati kurs koji je već počeo");
        return _courseRepository.Delete(courseId);

    }
    public int CancelCourse(long courseId)
    {
        var course = GetExistingCourse(courseId);
        _validator.ValidateCourseModificationTimeframe(course);
        return _courseRepository.Cancel(courseId);
    }
    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    
    public int UpdateClassroomCount(int classroomNumber)
    {
        if (classroomNumber <= 0) throw new CourseValidator.CourseValidationException("Broj učionica mora biti pozitivan broj.");
        
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }

    public void ReplaceTeacher(long courseId, long newTeacherId)
    {
        var course = GetExistingCourse(courseId);
        var newTeacher = GetTeacher(newTeacherId);
        _validator.ValidateTeacherSuitability(newTeacher, course);
        _courseRepository.ReplaceTeacher(courseId, newTeacherId);
    }
    
    public void RequestCourseEnrollment(long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        
        _validator.ValidateCourseIsAvailableForEnrollment(course); 
        _validator.ValidateStudentDoesNotHaveActiveCourse(_enrollmentRepository,studentId);
        _validator.ValidateNoExistingActiveRequest(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(_courseRepository,course);
        _enrollmentRepository.RequestCourseEnrollment(studentId, courseId);
    }

    public void CancelEnrollmentRequest(long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        var status = _enrollmentRepository.GetCourseEnrollmentStatus(studentId, courseId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCancellationIsAllowed(course.StartDate);
        _enrollmentRepository.CancelCourseEnrollmentRequest(studentId, courseId);
    }
    
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId)
    {
        var course = GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _validator.ValidateCourseIsNotFull(_courseRepository,course);
        _enrollmentRepository.AcceptCourseEnrollment(studentId, courseId);
        _enrollmentRepository.RejectOverlappingCourseEnrollmentRequests(studentId, course.StartDate, course.EndDate, courseId);
    }
    
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason)
    {
        var course = GetExistingCourse(courseId);
        _validator.ValidateTeacherIsOwner(course, teacherId);
        _validator.ValidateEnrollmentRequestIsPending(_enrollmentRepository,studentId, courseId);
        _enrollmentRepository.RejectCourseEnrollment(studentId, courseId, reason);
    }
    private Teacher GetTeacher(long teacherId)
    {
        var teacherRepository = new TeacherDbRepository();
        var teacher = teacherRepository.GetById(teacherId);
        return teacher ?? throw new CourseValidator.CourseValidationException($"Predavač sa ID {teacherId} ne postoji");
    }
    private Student GetStudentById(long studentId)
    {
        var studentRepo = new StudentDbRepository();
        return studentRepo.GetById(studentId) ?? throw new CourseValidator.CourseValidationException("Student nije pronađen.");
    }
    
    private bool IsCourseAvailable(Course course)
    {
        if (course.Status != CourseStatus.Scheduled) return false;
        if (course.StartDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(7))) return false;
        int currentEnrollments = _courseRepository.GetEnrollmentCount(course.Id);
        if (course.MaxStudents.HasValue && currentEnrollments >= course.MaxStudents.Value) return false;
        return true;
    }

    public List<Course> GetClosingCourses(long userId)
    {
        List<Course> courses = GetAllCourses()
            .Where(c => c.Status == CourseStatus.Closing &&
                        c.TeacherId == userId).ToList();
        return courses;
    }

    public void FinishCourse(long courseId)
    {
        _courseRepository.FinishCourse(courseId);
    }
    
    public long RescheduleFinishedCourse(Course course)
    {
        try
        {
            var endDate = course.StartDate.AddDays(course.DurationInWeeks * 7);
            _validator.ValidateTeacherScheduleConflict(course.TeacherId, course.StartDate, endDate, course.ClassDays);
            _validator.ValidateTeacherExamSessionConflict(course.TeacherId, course.StartDate, endDate,
                course.ClassDays);
            if (!course.IsOnline) _validator.ValidateClassroomAvailability(course.StartDate, endDate, course.ClassDays);

            long newId = _courseRepository.Insert(course);
            course.SetId(newId);
            return newId;
        }
        catch (Exception e)
        {
            Exception? current = e;

            int level = 0;

            while (current != null)
            {
                Console.WriteLine("==============");
                Console.WriteLine($"LEVEL: {level}");
                Console.WriteLine($"TYPE: {current.GetType().FullName}");
                Console.WriteLine($"MESSAGE: {current.Message}");
                Console.WriteLine("STACK TRACE:");
                Console.WriteLine(current.StackTrace);

                current = current.InnerException;
                level++;
            }
        }

        return -1;
    }
}
