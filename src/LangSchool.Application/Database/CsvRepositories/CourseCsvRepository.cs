using LangSchool.Application.Domain;
using Microsoft.Extensions.Logging;

namespace LangSchool.Application.Database.CsvRepositories;

public class CourseCsvRepository
{
    private readonly string _filePath;
    private const string Header = "Id, Teacher_id, Language, Language_level, Duration_in_weeks, Class_days, Start_date, Is_online, Max_students, Status, Director_created";

    public CourseCsvRepository() {
        var projectDirectory = Directory.GetCurrentDirectory();
        var srcDirectory = Path.GetFullPath(Path.Combine(projectDirectory, "..", "..", "..", ".."));
        var dataPath = Path.Combine(srcDirectory, "Data");
        
        if (!Directory.Exists(dataPath))
            Directory.CreateDirectory(dataPath);
        _filePath = Path.Combine(dataPath, "teachers.csv");
        if (!File.Exists(_filePath)) 
            File.WriteAllText(_filePath, Header + Environment.NewLine);
    }
    
    private List<Course> ReadAllFromFile()
    {
        var courses = new List<Course>();
        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(';');
            if (parts.Length < 12) continue;

            var course = Course.LoadFromDatabase(
                Convert.ToInt64(parts[0]),
                Convert.ToInt64(parts[1]), 
                parts[2], 
                (LanguageLevel) Enum.Parse(typeof(LanguageLevel), parts[3]), 
                Convert.ToInt32(parts[4]), 
                ClassDaysExtensions.DisplayStringToClassDays(parts[5]),
                DateOnly.Parse(parts[6]), 
                Convert.ToBoolean(parts[7]), 
                parts[8] == "null"?null:Convert.ToInt32(parts[8]),
                (CourseStatus) Enum.Parse(typeof(CourseStatus), parts[9]), 
                Convert.ToBoolean(parts[10]));
            courses.Add(course);
        }
        return courses;
    }
    
    private void WriteAllToFile(List<Course> courses)
    {
        var lines = new List<string> { Header };

        foreach (var c in courses)
        {
            var line = $"{c.Id};" + $"{c.TeacherId};" + $"{c.Language};" + $"{c.LanguageLevel.ToString()};" + $"{c.DurationInWeeks};" + $"{c.ClassDays};" + $"{c.StartDate};" + $"{c.IsOnline};" + $"{c.MaxStudents};" + $"{c.Status.ToString()};" + $"{c.DirectorCreated}";
            lines.Add(line);
        }

        File.WriteAllLines(_filePath, lines);
    }

    public Course? GetById(long id)
    {
        return ReadAllFromFile().FirstOrDefault(c => c.Id == id);
    }

    public long Insert(Course course)
    {
        var courses = ReadAllFromFile();
        long newId = courses.Count > 0 ? courses.Max(t => t.Id) + 1 : 1;
        var newCourse = Course.LoadFromDatabase(
            newId, 
            course.TeacherId,
            course.Language,
            course.LanguageLevel, 
            course.DurationInWeeks,
            course.ClassDays,
            course.StartDate,
            course.IsOnline, 
            course.MaxStudents, 
            course.Status,
            course.DirectorCreated);
        courses.Add(course);
        WriteAllToFile(courses);
        return newId;
    }

    public int Update(Course course)
    {
        var courses = ReadAllFromFile();
        var index = courses.FindIndex(c => c.Id == course.Id);
        if (index == -1) throw new Exception("Predavač nije pronađen!");
        courses[index] = course;
        WriteAllToFile(courses);
        return 1;
    }

    public int Delete(Course course)
    {
        var courses = ReadAllFromFile();
        courses.SingleOrDefault(c => c.Id == course.Id);
        //if (existing == null) throw new Exception("Kurs nije pronađen!");
        WriteAllToFile(courses);
        return 1;
    }

    public List<Course> GetAllTeachers()
    {
        return ReadAllFromFile();
    }
}
