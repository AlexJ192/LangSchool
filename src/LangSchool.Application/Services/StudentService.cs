using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Application.Services;

public class StudentService : UserService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository? studentRepository = null)
    {
        _studentRepository = studentRepository ?? new StudentDbRepository();
    }

    public void ValidateStudent(Student student)
    {
        ValidateUser(student);

        if (string.IsNullOrWhiteSpace(student.Id.ToString()))
            throw new Exception("Unesite Id studenta!");

        if (!Enum.IsDefined(typeof(EducationLevel), student.EducationLevel))
            throw new Exception("Izaberite nivo obrazovanja!");
    }

    public void CreateStudent(Student student)
    {
        ValidateStudent(student);

        if (_studentRepository.GetByEmail(student.EmailAddress) != null)
            throw new Exception("Predavac vec postoji!");
        _studentRepository.Insert(student);
    }

    public void UpdateStudent(Student student)
    {
        ValidateStudent(student);
        Student? existingStudent = _studentRepository.GetById(student.Id);

        if (existingStudent == null)
            throw new Exception("Student nije pronadjen");

        if (existingStudent.EmailAddress != student.EmailAddress)
        {
            Student? studentWithSameEmail = _studentRepository.GetByEmail(student.EmailAddress);

            if (studentWithSameEmail != null)
                throw new Exception("Email vec postoji! Izaberite drugi email!");
        }

        _studentRepository.Update(student);
    }

    public void DeleteStudent(Student student)
    {
        student.Delete();
        UpdateStudent(student);

        bool hasActiveCourse = _studentRepository.HasActiveCourse(student);
        bool hasExamSessions = _studentRepository.HasExamCourse(student);
        if (!hasActiveCourse && !hasExamSessions)
            _studentRepository.Delete(student.Id);
        else if (hasActiveCourse)
            throw new Exception("Predavac ima bar jedan aktivan kurs! Ne mozete ga obrisati!");
        else if (hasExamSessions)
            throw new Exception("Predavac ima termin ispita! Ne mozete ga obrisati!");
    }
    
    public void DeleteStudent(long userId)
    {
        Student student = GetStudentById(userId);
        student.Delete();
        UpdateStudent(student);
    }

    public List<Student> GetAllTeachers()
    {
        return _studentRepository.GetAllStudents();
    }
    
    public Student GetStudentById(long userId)
    {
        return _studentRepository.GetById(userId);
    }

    
}