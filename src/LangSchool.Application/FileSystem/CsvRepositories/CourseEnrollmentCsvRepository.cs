using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using CourseEnrollment = LangSchool.Application.Domain.CourseEnrollment;
using CourseEnrollmentStatus = LangSchool.Application.Domain.CourseEnrollmentStatus;

namespace LangSchool.Application.FileSystem.CsvRepositories;

public class CourseEnrollmentCsvRepository:ICourseEnrollmentCsvRepository
{
    private readonly string _filePath;
    private const string Header = "StudentId,CourseId,Status,Grade";

    public CourseEnrollmentCsvRepository() {
        var projectDirectory = Directory.GetCurrentDirectory();
        var srcDirectory = Path.GetFullPath(Path.Combine(projectDirectory, "..", "..", "..", ".."));
        var dataPath = Path.Combine(srcDirectory, "LangSchool.FileSystem");
        
        if (!Directory.Exists(dataPath))
            Directory.CreateDirectory(dataPath);
        _filePath = Path.Combine(dataPath, "Data", "course_enrollments.csv");
        if (!File.Exists(_filePath)) 
            File.WriteAllText(_filePath, Header + Environment.NewLine);
    }
    
    private List<CourseEnrollment> ReadAllFromFile()
    {
        var enrollments = new List<CourseEnrollment>();
        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var enrollment = new CourseEnrollment(
                Convert.ToInt64(parts[0]),
                Convert.ToInt64(parts[1]),
                (CourseEnrollmentStatus) Enum.Parse(typeof(CourseEnrollmentStatus), parts[2]),
                Convert.ToInt32(parts[3]));
            enrollments.Add(enrollment);
        }
        return enrollments;
    }
    
    private void WriteAllToFile(List<CourseEnrollment> enrollments)
    {
        var lines = new List<string> { Header };

        foreach (var e in enrollments)
        {
            var line = $"{e.StudentId};" + $"{e.CourseId};" + $"{e.Status};" + $"{e.Grade}";
            lines.Add(line);
        }

        File.WriteAllLines(_filePath, lines);
    }

    public CourseEnrollment? GetById(long studentId, long courseId)
    {
        return ReadAllFromFile().FirstOrDefault(e 
            => e.StudentId == studentId 
               && e.CourseId == courseId
               && e.Status != CourseEnrollmentStatus.Deleted);
    }

    public void Insert(CourseEnrollment enrollment)
    {
        var enrollments = ReadAllFromFile();
        enrollments.Add(enrollment);
        WriteAllToFile(enrollments);
    }

    public int Update(CourseEnrollment enrollment)
    {
        if (enrollment.Status == CourseEnrollmentStatus.Deleted)
        {
            Delete(enrollment);
            return 0;
        }
        var enrollments = ReadAllFromFile();
        var index = enrollments.FindIndex(e =>
            e.StudentId == enrollment.StudentId
            && e.CourseId == enrollment.CourseId);
        if (index == -1) throw new Exception("Predavač nije pronađen!");
        enrollments[index] = enrollment;
        WriteAllToFile(enrollments);
        return 1;
    }

    public int Delete(CourseEnrollment enrollment)
    {
        var enrollments = ReadAllFromFile();
        enrollments.SingleOrDefault(e => 
            e.StudentId == enrollment.StudentId
            && e.CourseId == enrollment.CourseId);
        //if (existing == null) throw new Exception("Kurs nije pronađen!");
        WriteAllToFile(enrollments);
        return 1;
    }

    public List<CourseEnrollment> GetAllCourseEnrollments()
    {
        return ReadAllFromFile();
    }

    public void CancelCourseEnrollment(long studentId, long courseId) {
        Update(new CourseEnrollment(studentId, courseId, CourseEnrollmentStatus.Withdrawn, 0));
    }
    
    public void DeleteCourseEnrollments(long studentId, long courseId) {
        Delete(new CourseEnrollment(studentId, courseId, CourseEnrollmentStatus.Deleted, 0));
    }
    public void AcceptCourseEnrollment(long studentId, long courseId) {
        Update(new CourseEnrollment(studentId, courseId, CourseEnrollmentStatus.Accepted, 0));
    }
    public void RejectCourseEnrollment(long studentId, long courseId) {
        Update(new CourseEnrollment(studentId, courseId, CourseEnrollmentStatus.Rejected, 0));
    }
    public void SynchronizeWithDatabase(List<CourseEnrollment> enrollments) {
        var allEnrollments = new List<CourseEnrollment>();
        allEnrollments.AddRange(enrollments);
        WriteAllToFile(allEnrollments);
    }
}