using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

namespace LangSchool.Application.FileSystem.CsvRepositories;

public class CourseCsvRepository : ICourseCsvRepository
{
    private readonly string _filePath;
    private readonly string _configFilePath;
    private const string Header = "Id;TeacherId;Language;LanguageLevel;DurationInWeeks;ClassDays;StartDate;IsOnline;MaxStudents;Status;DirectorCreated";
    public CourseCsvRepository() {
        var projectDirectory = Directory.GetCurrentDirectory();
        var srcDirectory = Path.GetFullPath(Path.Combine(projectDirectory, "..", "..", "..", ".."));
        var dataPath = Path.Combine(srcDirectory, "LangSchool.FileSystem");
        
        if (!Directory.Exists(dataPath))
            Directory.CreateDirectory(dataPath);
        _filePath = Path.Combine(dataPath,"Data", "courses.csv");
        _configFilePath = Path.Combine(dataPath,"Data", "config.csv");
        if (!File.Exists(_filePath)) 
            File.WriteAllText(_filePath, Header + Environment.NewLine);
        if (!File.Exists(_configFilePath)) 
            File.WriteAllText(_configFilePath, "2");
    }
    private List<Course> ReadAllFromFile() {
        var courses = new List<Course>();
        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1)) {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 11) continue;
            var course = new Course(id: Convert.ToInt64(parts[0]), teacherId: Convert.ToInt64(parts[1]), language: parts[2], languageLevel: Enum.Parse<LanguageLevel>(parts[3]), durationInWeeks: Convert.ToInt32(parts[4]), classDays: Enum.Parse<ClassDays>(parts[5]), startDate: DateOnly.Parse(parts[6]), isOnline: Convert.ToBoolean(parts[7]), maxStudents: string.IsNullOrEmpty(parts[8]) ? null : Convert.ToInt32(parts[8]), status: Enum.Parse<CourseStatus>(parts[9]), directorCreated: Convert.ToBoolean(parts[10]));
            courses.Add(course);
        }
        return courses;
    }
    private void WriteAllToFile(List<Course> courses) {
        var lines = new List<string> { Header };

        foreach (var course in courses)
        {
            int maxStudents = course.MaxStudents.HasValue && course.MaxStudents.Value != 0 ? course.MaxStudents.Value : 0;
            var line = $"{course.Id};" + $"{course.TeacherId};" + $"{course.Language};" + $"{course.LanguageLevel.ToString()};" + $"{course.DurationInWeeks};" + $"{course.ClassDays.ToString()};" + $"{course.StartDate:yyyy-MM-dd};" + $"{course.IsOnline};" + $"{maxStudents};" + $"{course.Status.ToString()};" + $"{course.DirectorCreated}";
            lines.Add(line);
        }

        File.WriteAllLines(_filePath, lines);
    }
    public Course? GetById(long id) {
        return ReadAllFromFile().FirstOrDefault(c => c.Id == id);
    }
    public List<Course> GetByTeacherId(long teacherId) {
        return ReadAllFromFile().Where(c => c.TeacherId == teacherId).ToList();
    }
    public List<Course> GetAllCourses() {
        return ReadAllFromFile().ToList();
    }
    public long Insert(Course course) {
        var courses = ReadAllFromFile();
        if (course.Id == 0)
        {
            long newId = courses.Count > 0 ? courses.Max(c => c.Id) + 1 : 1;
            var newCourse = new Course(newId, course.TeacherId, course.Language, course.LanguageLevel, course.DurationInWeeks, course.ClassDays, course.StartDate, course.IsOnline, course.MaxStudents, course.Status, course.DirectorCreated);
            courses.Add(newCourse);
            WriteAllToFile(courses);
            return newId;
        }
        courses.Add(course);
        WriteAllToFile(courses);
        return course.Id;
        
    }
    public int Update(Course course) {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == course.Id);
        if (index == -1) throw new Exception("Kurs nije pronađen!");
        courses[index] = course;
        WriteAllToFile(courses);
        return 1;
    }
    public int Delete(long courseId) {
        var courses = ReadAllFromFile();
        var existing = courses.FirstOrDefault(c => c.Id == courseId);
        if (existing == null) throw new Exception("Kurs nije pronađen!");
        courses.Remove(existing);
        WriteAllToFile(courses);
        return 1;
    }
    public int Cancel(long courseId) {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == courseId);
        if (index == -1) throw new Exception("Kurs nije pronađen!");
        var old = courses[index];
        courses[index] = new Course(old.Id, old.TeacherId, old.Language, old.LanguageLevel, old.DurationInWeeks, old.ClassDays, old.StartDate, old.IsOnline, old.MaxStudents, CourseStatus.Cancelled, old.DirectorCreated);
        WriteAllToFile(courses);
        return 1;
    }
    public void ReplaceTeacher(long courseId, long teacherId) {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == courseId);
        if (index == -1) throw new Exception("Kurs nije pronađen!");
        var old = courses[index];
        courses[index] = new Course(old.Id, teacherId, old.Language, old.LanguageLevel, old.DurationInWeeks, old.ClassDays, old.StartDate, old.IsOnline, old.MaxStudents, old.Status, old.DirectorCreated);
        WriteAllToFile(courses);
    }
    public void UndoTeacher(long courseId) {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == courseId);
        if (index == -1) throw new Exception("Kurs nije pronađen!");
        var old = courses[index];
        courses[index] = new Course(old.Id, 0, old.Language, old.LanguageLevel, old.DurationInWeeks, old.ClassDays, old.StartDate, old.IsOnline, old.MaxStudents, old.Status, old.DirectorCreated);
        WriteAllToFile(courses);
    }
    public int UpdateClassroomCount(int classroomNumber) {
        File.WriteAllText(_configFilePath, classroomNumber.ToString());
        return 1;
    }
    public void FinishCourse(long courseId) {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == courseId);
        if (index == -1) throw new Exception("Kurs nije pronađen!");
        var old = courses[index];
        courses[index] = new Course(old.Id, old.TeacherId, old.Language, old.LanguageLevel, old.DurationInWeeks, old.ClassDays, old.StartDate, old.IsOnline, old.MaxStudents, CourseStatus.Finished, old.DirectorCreated);
        WriteAllToFile(courses);
    }
    public void UpdateCoursesForDeletedTeacher(Teacher teacher) {
        var courses = ReadAllFromFile();
        var teacherCourses = courses.Where(c => c.TeacherId == teacher.Id).ToList();
        foreach (var course in teacherCourses){
            if (course.DirectorCreated) {
                var index = courses.FindIndex(c => c.Id == course.Id);
                var old = courses[index];
                courses[index] = new Course(old.Id, 0, old.Language, old.LanguageLevel, old.DurationInWeeks, old.ClassDays, old.StartDate, old.IsOnline, old.MaxStudents, old.Status, old.DirectorCreated);
            }
            else {
                courses.Remove(course);
            }
        }
        WriteAllToFile(courses);
    }
    public void SynchronizeWithDatabase(List<Course> courses) {
        var allCourses = new List<Course>();
        allCourses.AddRange(courses);
        WriteAllToFile(allCourses);
    }
}