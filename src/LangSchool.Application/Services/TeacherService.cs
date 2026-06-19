using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Application.Services.Mappers;

namespace LangSchool.Application.Services;

public class TeacherService : UserService, ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly ITeacherCsvRepository _teacherCsvRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseCsvRepository _courseCsvRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly ITeacherRatingRepository _teacherRatingRepository;
    private readonly IUndoRedoActionCsvRepository _undoRedoActionCsvRepository;
    private readonly DateRangeValidator _dateRangeValidator;
    private readonly ICourseQueryService _courseQueryService;
    private readonly CourseValidator _validator;
    private readonly TeacherValidator _teacherValidator;
    public TeacherService(ITeacherRepository teacherRepository, ITeacherCsvRepository teacherCsvRepository, ICourseCsvRepository courseCsvRepository, UndoRedoActionCsvRepository undoRedoActionCsvRepository, ICourseQueryService? courseQueryService=null, CourseValidator? courseValidator=null,TeacherValidator? teacherValidator=null, ICourseRepository? courseRepository=null, IExamSessionDbRepository? examSessionRepository=null) {
        _teacherRepository = teacherRepository;
        _teacherCsvRepository = teacherCsvRepository;
        _undoRedoActionCsvRepository = undoRedoActionCsvRepository;
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _courseCsvRepository = courseCsvRepository;
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _teacherRatingRepository = new TeacherRatingDbRepository();
        _courseQueryService = courseQueryService ?? new CourseQueryService();
        _dateRangeValidator = new DateRangeValidator(_courseRepository, _examSessionRepository);
        _teacherValidator = new TeacherValidator();
        _validator = courseValidator ?? new CourseValidator(_courseRepository,_dateRangeValidator,_teacherValidator);
        _teacherCsvRepository.SynchronizeWithDatabase(_teacherRepository.GetAllTeachers());
    }
    public Teacher? GetById(long teacherId)=>_teacherRepository.GetById(teacherId);
    public void ValidateTeacher(Teacher teacher) {
        ValidateUser(teacher);
        ValidateTeacherId(teacher);
        ValidateLanguages(teacher);
        ValidateLanguageLevels(teacher);
        ValidateLanguageAndLevelsMatch(teacher);
    }
    private static void ValidateTeacherId(Teacher teacher) { if (string.IsNullOrWhiteSpace(teacher.Id.ToString())) throw new Exception("Unesite ID predavača."); }
    private static void ValidateLanguages(Teacher teacher) { if (string.IsNullOrWhiteSpace(teacher.Language)) throw new Exception("Jezik je obavezno polje."); }
    private static void ValidateLanguageLevels(Teacher teacher) {
        if(string.IsNullOrWhiteSpace(teacher.LanguageLevel)) throw new Exception("Nivo jezika je obavezno polje.");
        var languageLevels = teacher.LanguageLevel.Split(',').Select(lang => lang.Trim().ToUpper()).ToList();
        foreach (var levelString in languageLevels) {
            if (!Enum.TryParse<LanguageLevel>(levelString, true, out _)) throw new Exception($"Nevažeći nivo: {levelString}. Dozvoljeni nivoi: {string.Join(", ", Enum.GetNames<LanguageLevel>())}");
        }
    }
    private static void ValidateLanguageAndLevelsMatch(Teacher teacher) {
        var languages = teacher.Language.Split(',').Select(lang => lang.Trim()).ToList();
        var languageLevels = teacher.LanguageLevel.Split(',').Select(lang => lang.Trim().ToUpper()).ToList();
        if (languages.Count != languageLevels.Count) throw new Exception($"Broj jezika ({languages.Count}) mora biti jednak broju nivoa ({languageLevels.Count})!");
    }
    public long CreateTeacher(TeacherInputDto teacherInputDto)
    {
        var teacher = TeacherMapper.MapToTeacher(teacherInputDto);
        ValidateTeacher(teacher);
        if (_teacherRepository.GetByEmail(teacher.EmailAddress) != null) throw new Exception("Predavač  već postoji!");
        long newId = _teacherRepository.Insert(teacher);
        teacher.SetId(newId); 
        _teacherCsvRepository.Insert(teacher);
        return newId;
    }
    public int UpdateTeacher(TeacherInputDto teacherInputDto)
    {
        var teacher = TeacherMapper.MapToTeacher(teacherInputDto);
        ValidateTeacher(teacher);
        Teacher? existingTeacher = _teacherRepository.GetById(teacher.Id);
        if (existingTeacher == null) throw new Exception("Predavač nije pronađen");
        if (existingTeacher.EmailAddress != teacher.EmailAddress) {
            Teacher? teacherWithSameEmail = _teacherRepository.GetByEmail(teacher.EmailAddress);
            if (teacherWithSameEmail != null) throw new Exception("Email već postoji! Izaberite drugi email!");
        }
        int result = _teacherRepository.Update(teacher);
        _teacherCsvRepository.Update(teacher);
        return result;
    }
    public int DeleteTeacher(long teacherId)
    {
        Teacher? teacher = _teacherRepository.GetById(teacherId);
        if (teacher == null) throw new Exception("Predavač nije pronađen");
        return DeleteTeacher(teacher);
    }
    private int DeleteTeacher(Teacher teacher)
    {
        if (HasActiveCourse(teacher)) throw new Exception("Predavač  ima bar jedan aktivan kurs! Ne možete ga obrisati!");
        if (HasFutureExam(teacher)) throw new Exception("Predavač  ima termin ispita! Ne mozete ga obrisati!");
        int result = _teacherRepository.Delete(teacher);
        _teacherCsvRepository.Delete(teacher);
        _courseCsvRepository.UpdateCoursesForDeletedTeacher(teacher);
        return result;
    }
    public List<Teacher> GetAllTeachers()=> _teacherRepository.GetAllTeachers();
    public bool HasActiveCourse(Teacher teacher) {
        var teacherCourses = _courseRepository.GetByTeacherId(teacher.Id);
        return teacherCourses.Any(c => c.Status == CourseStatus.Active);
    }
    public bool HasFutureExam(Teacher teacher) {
        var teacherExams = _examSessionRepository.GetByTeacherId(teacher.Id);
        return teacherExams.Any(e => e.ExamDateTime > DateTime.Now && e.Status != ExamSessionStatus.Cancelled);
    }
    public List<Teacher> GetTeachersByLanguageAndLevel(string language, LanguageLevel level, ClassDays days, DateOnly startDate, int durationInWeeks) {
        var allTeachers = _teacherRepository.GetAllTeachers();
        var filteredTeachers = new List<Teacher>();
        var endDate = startDate.AddDays(durationInWeeks * 7);
        foreach (var teacher in allTeachers) {
            if (IsTeacherQualified(teacher, language, level)) {
                var range = DateRangeDto.Create(teacher.Id, startDate, endDate, days);
                bool hasConflict = _dateRangeValidator.HasCourseConflict(range);
                if (!hasConflict) filteredTeachers.Add(teacher);
            }
        }
        return filteredTeachers.OrderByDescending(t => GetTeacherLevelForLanguage(t, language)).ThenByDescending(t => GetTeacherAverageRating(t.Id)).ToList();
    }
    private bool IsTeacherQualified(Teacher teacher, string targetLanguage, LanguageLevel targetLevel) {
        var languages = teacher.Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = teacher.LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        for (int i = 0; i < languages.Count; i++) {
            if (i >= levels.Count) break;
            if (languages[i].Equals(targetLanguage, StringComparison.OrdinalIgnoreCase)) {
                if (IsLevelSufficient(levels[i], targetLevel.ToString())) return true;
            }
        }
        return false;
    }
    private int GetTeacherLevelForLanguage(Teacher teacher, string targetLanguage) {
        var languages = teacher.Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = teacher.LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        for (int i = 0; i < languages.Count; i++) {
            if (i >= levels.Count) break;
            if (languages[i].Equals(targetLanguage, StringComparison.OrdinalIgnoreCase)) return GetLevelValue(levels[i]);
        }
        return 0;
    }
    private bool IsLevelSufficient(string teacherLevel, string requiredLevel) => GetLevelValue(teacherLevel) >= GetLevelValue(requiredLevel);
    private int GetLevelValue(string level) => level.ToUpper() switch { "A1" => 1, "A2" => 2, "B1" => 3, "B2" => 4, "C1" => 5, "C2" => 6, _ => 0 };
    public double GetTeacherAverageRating(long teacherId) => _teacherRatingRepository.GetAverageRatingForTeacher(teacherId);
    public void ReplaceTeacher(long courseId, long newTeacherId)
    {
        var course = _courseQueryService.GetExistingCourse(courseId);
        var newTeacher = GetTeacher(newTeacherId);
        _validator.ValidateTeacherSuitability(newTeacher, course);
        _courseRepository.ReplaceTeacher(courseId, newTeacherId);
        _courseCsvRepository.ReplaceTeacher(courseId, newTeacherId);
    }
    public void UndoTeacher(long courseId) {
        var oldTeacher = _courseQueryService.GetCourseById(courseId).TeacherId;
        _courseRepository.UndoTeacher(courseId);
        _courseCsvRepository.UndoTeacher(courseId);
        var action = new UndoRedoAction("AssignTeacherToCourse", "Course", courseId, oldTeacher, 0, true, DateTime.Now);
        _undoRedoActionCsvRepository.InsertAction(action);
    }
    public void UndoTeacherExam(long examId)
    {
        var oldTeacher = _examSessionRepository.GetById(examId).TeacherId;
        _examSessionRepository.UndoTeacher(examId);
        var action = new UndoRedoAction("AssignTeacherToExam", "ExamSession", examId, oldTeacher, 0, true, DateTime.Now);
        _undoRedoActionCsvRepository.InsertAction(action);
    }
    private Teacher GetTeacher(long teacherId) {
        var teacherRepository = new TeacherDbRepository();
        var teacher = teacherRepository.GetById(teacherId);
        return teacher ?? throw new CourseValidator.CourseValidationException($"Predavač sa ID {teacherId} ne postoji");
    }
    public long CreateTeacher(Teacher teacher)
    {
        var dto = new TeacherInputDto
        {
            Name = teacher.Name,
            Surname = teacher.Surname,
            Gender = teacher.Gender,
            DateOfBirth = teacher.DateOfBirth,
            PhoneNumber = teacher.PhoneNumber,
            EmailAddress = teacher.EmailAddress,
            Password = teacher.Password,
            Language = teacher.Language,
            LanguageLevel = teacher.LanguageLevel,
            DateAdded = teacher.DateAdded
        };
        return CreateTeacher(dto);
    }
}
