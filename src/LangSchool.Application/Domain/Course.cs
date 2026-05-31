namespace LangSchool.Application.Domain;

public class Course
{
    public const int ClassDurationMinutes = 90;
    public long Id { get; private set; }
    public long TeacherId { get; private set; }
    public string Language { get; private set; }
    public LanguageLevel LanguageLevel { get; private set; }
    public int DurationInWeeks { get; private set; }
    public ClassDays ClassDays { get; private set; }
    public DateOnly StartDate { get; private set; }
    public bool IsOnline { get; private set; }
    public int? MaxStudents { get; private set; } //null means unlimited for online classes
    public CourseStatus Status { get; private set; }
    public bool DirectorCreated { get; private set; }

    public bool CanBeUpdated => StartDate.ToDateTime(TimeOnly.MinValue) > DateTime.Today.AddDays(7);
    public DateOnly EndDate => StartDate.AddDays(DurationInWeeks * 7);

    private Course(long id, long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents, CourseStatus status, bool directorCreated)
    {
        Id = id; TeacherId = teacherId; Language = language; LanguageLevel = languageLevel; DurationInWeeks = durationInWeeks; ClassDays = classDays; StartDate = startDate; IsOnline = isOnline; MaxStudents = maxStudents; Status = status; DirectorCreated = directorCreated;
    }
    public static Course LoadFromDatabase(long id, long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents, CourseStatus status, bool directorCreated = false)=>new Course(id, teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents, status, directorCreated);
    public void SetId(long id)
    {
        if (Id != 0) throw new InvalidOperationException("Course already has an id");
        if (id <= 0) throw new ArgumentException("Id must be positive");
        Id = id;
    }
    public static Course CreateNew(long teacherId, string language, LanguageLevel languageLevel, int durationInWeeks, ClassDays classDays, DateOnly startDate, bool isOnline, int? maxStudents, bool directorCreated = false)=>new Course(0, teacherId, language, languageLevel, durationInWeeks, classDays, startDate, isOnline, maxStudents, CourseStatus.Scheduled, directorCreated);
    
    public bool OverlapsWith(Course other)
    {
        if (other == null) return false;
        return Id != other.Id && Status != CourseStatus.Cancelled && other.Status != CourseStatus.Cancelled && StartDate < other.EndDate && EndDate > other.StartDate && (ClassDays & other.ClassDays) != 0;
    }
    public bool IsAvailableForEnrollment(DateOnly today, int currentEnrollments)=> Status == CourseStatus.Scheduled && StartDate > today.AddDays(7) && (!MaxStudents.HasValue || currentEnrollments < MaxStudents.Value);
    public bool CanBeModified(DateOnly today)=>StartDate.ToDateTime(TimeOnly.MinValue) > today.ToDateTime(TimeOnly.MinValue).AddDays(7);
    
    public bool IsFull(int currentEnrollments)=>MaxStudents.HasValue && currentEnrollments >= MaxStudents.Value;
    public bool IsActiveOnDate(DateOnly date)=>Status == CourseStatus.Active && StartDate <= date && date <= EndDate;
    public bool IsFinished(DateOnly today)=>Status == CourseStatus.Finished || EndDate < today;
    public bool StartsInFuture(DateOnly today)=>StartDate > today.AddDays(7);
    
}