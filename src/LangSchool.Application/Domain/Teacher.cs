namespace LangSchool.Application.Domain;

public class Teacher : User
{
    public string Language { get; private set; }
    public string LanguageLevel { get; private set; }
    public DateTime DateAdded { get; private set; }
    public Teacher(string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber, string emailAddress, string password, string language, string languageLevel, DateTime dateAdded, bool isDeleted=false) : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher, isDeleted)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }

    public Teacher(long id, string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber, string emailAddress, string password, string language, string languageLevel, DateTime dateAdded, bool isDeleted = false) : base(id, name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher, isDeleted)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }
    public bool CanTeach(Course course)
    {
        if (course == null) return false;
        var languages = Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        for (int i = 0; i < languages.Count && i < levels.Count; i++)
        {
            if (languages[i].Equals(course.Language, StringComparison.OrdinalIgnoreCase))
            {
                if (IsLevelSufficient(levels[i], course.LanguageLevel.ToString())) return true;
            }
        }
        return false;
    }
    public bool HasActiveCourse(IEnumerable<Course> courses, DateOnly today)=> courses.Any(c => c.TeacherId == Id && c.IsActiveOnDate(today));
    public bool HasFutureExam(IEnumerable<ExamSession> exams, DateTime now)=>exams.Any(e => e.TeacherId == Id && e.ExamDateTime > now && !e.IsCancelled());
    public string? GetLevelForLanguage(string targetLanguage)
    {
        var languages = Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        for (int i = 0; i < languages.Count && i < levels.Count; i++)
        {
            if (languages[i].Equals(targetLanguage, StringComparison.OrdinalIgnoreCase)) return levels[i];
        }
        return null;
    }
    private static bool IsLevelSufficient(string teacherLevel, string requiredLevel)
    {
        var levels = new[] { "A1", "A2", "B1", "B2", "C1", "C2" };
        int teacherIndex = Array.IndexOf(levels, teacherLevel);
        int requiredIndex = Array.IndexOf(levels, requiredLevel);
        return teacherIndex >= requiredIndex;
    }
    public void SetId(long id)
    {
        if (Id != 0) throw new InvalidOperationException("Teacher already has an id");
        if (id <= 0) throw new ArgumentException("Id must be positive");
        Id = id;
    }
}
