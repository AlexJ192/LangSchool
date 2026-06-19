using LangSchool.Application.Domain;
using LangSchool.Application.Domain.RepositoryInterfaces;
using Microsoft.Extensions.Logging;

namespace LangSchool.FileSystem.Repositories;

public class TeacherCsvRepository : ITeacherCsvRepository
{
    private readonly string _filePath;
    private const string Header = "Id;Name;Surname;Gender;DateOfBirth;PhoneNumber;EmailAdress;Password;Language;LanguageLevel;DateAdded;IsDeleted";

    public TeacherCsvRepository()
    {
        var projectDirectory = Directory.GetCurrentDirectory();
        var srcDirectory = Path.GetFullPath(Path.Combine(projectDirectory, "..", "..", "..", ".."));
        var dataPath = Path.Combine(srcDirectory, "LangSchool.FileSystem");
        
        if (!Directory.Exists(dataPath))
            Directory.CreateDirectory(dataPath);
        _filePath = Path.Combine(dataPath,"Data", "teachers.csv");
        if (!File.Exists(_filePath)) 
            File.WriteAllText(_filePath, Header + Environment.NewLine);
    }
    
    private List<Teacher> ReadAllFromFile()
    {
        var teachers = new List<Teacher>();
        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(';');
            if (parts.Length < 12) continue;

            var teacher = new Teacher(id: Convert.ToInt64(parts[0]), name: parts[1], surname: parts[2],
                gender: (Gender)Convert.ToInt32(parts[3]), dateOfBirth: DateTime.Parse(parts[4]), phoneNumber: parts[5],
                emailAddress: parts[6], password: parts[7], language: parts[8], languageLevel: parts[9],
                dateAdded: DateTime.Parse(parts[10]), isDeleted: Convert.ToBoolean(parts[11]));
            teachers.Add(teacher);
        }
        return teachers;
    }
    
    private void WriteAllToFile(List<Teacher> teachers)
    {
        var lines = new List<string> { Header };

        foreach (var teacher in teachers)
        {
            var line = $"{teacher.Id};" + $"{teacher.Name};" + $"{teacher.Surname};" + $"{(int)teacher.Gender};" + $"{teacher.DateOfBirth:yyyy-MM-dd};" + $"{teacher.PhoneNumber};" + $"{teacher.EmailAddress};" + $"{teacher.Password};" + $"{teacher.Language};" + $"{teacher.LanguageLevel};" + $"{teacher.DateAdded:yyyy-MM-dd};" + $"{teacher.IsDeleted}";
            lines.Add(line);
        }

        File.WriteAllLines(_filePath, lines);
    }

    public Teacher? GetById(long id)
    {
        return ReadAllFromFile().FirstOrDefault(t => t.Id == id);
    }

    public Teacher? GetByEmail(string email)
    {
        return ReadAllFromFile().FirstOrDefault(t => t.EmailAddress == email);
    }

    public long Insert(Teacher teacher)
    {
        var teachers = ReadAllFromFile();
        if (teacher.Id == 0)
        {
            long newId = teachers.Count > 0 ? teachers.Max(t => t.Id) + 1 : 1;
            var newTeacher = new Teacher(newId, teacher.Name, teacher.Surname, teacher.Gender, teacher.DateOfBirth,
                teacher.PhoneNumber, teacher.EmailAddress, teacher.Password, teacher.Language, teacher.LanguageLevel,
                teacher.DateAdded, teacher.IsDeleted);
            teachers.Add(newTeacher);
            WriteAllToFile(teachers);
            return newId;
        }
        teachers.Add(teacher);
        WriteAllToFile(teachers);
        return teacher.Id;
    }

    public int Update(Teacher teacher)
    {
        var teachers = ReadAllFromFile();
        var index = teachers.FindIndex(t => t.Id == teacher.Id);
        if (index == -1) throw new Exception("Predavač nije pronađen!");
        teachers[index] = teacher;
        WriteAllToFile(teachers);
        return 1;
    }

    public int Delete(Teacher teacher)
    {
        var teachers = ReadAllFromFile();
        var existing = teachers.FirstOrDefault(t => t.Id == teacher.Id);
        if (existing == null) throw new Exception("Predavač nije pronađen!");
        existing.MarkAsDeleted();
        WriteAllToFile(teachers);
        return 1;
    }

    public List<Teacher> GetAllTeachers()
    {
        return ReadAllFromFile().Where(t => !t.IsDeleted).ToList();
    }
    public void SynchronizeWithDatabase(List<Teacher> teachers) {
        var allTeachers = new List<Teacher>();
        allTeachers.AddRange(teachers);
        WriteAllToFile(allTeachers);
    }
}