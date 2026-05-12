using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class StudentService : UserService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository? studentRepository = null)
    {
        _studentRepository = studentRepository ?? new StudentDbRepository();
    }
    public long RegisterStudent(Student student)
    {
        ValidateStudent(student);
        if (_studentRepository.GetByEmail(student.EmailAddress) != null)
            throw new UserValidationException("Student sa ovom email adresom već postoji!");
        return _studentRepository.Insert(student);
    }
    public void ValidateStudent(Student student)
    {
        ValidateUser(student);
        if (string.IsNullOrWhiteSpace(student.Id.ToString()))
            throw new Exception("Unesite Id studenta!");

        if (!Enum.IsDefined(typeof(EducationLevel), student.EducationLevel))
            throw new Exception("Odaberite ispravnu stručnu spremu.");
    }

    public long CreateStudent(Student student)
    {
        ValidateStudent(student);

        if (_studentRepository.GetByEmail(student.EmailAddress) != null)
            throw new Exception("Predavac vec postoji!");
        return _studentRepository.Insert(student);
    }

    public int UpdateStudent(Student student)
    {
        ValidateStudent(student);
        Student existing = GetStudentById(student.Id);

        bool emailChangedToExistingOne = existing.EmailAddress != student.EmailAddress && _studentRepository.GetByEmail(student.EmailAddress) != null;
        if (emailChangedToExistingOne)
            throw new UserValidationException("Email adresa već postoji. Izaberite drugi email!");
        if (_studentRepository.HasActiveCourseOrExam(student.Id))
            throw new UserValidationException(
                "Nije moguće izmeniti podatke dok ste prijavljeni na aktivan ispit ili kurs.");
        return _studentRepository.Update(student);
    }


    public int DeleteStudent(long studentId)
    {
        GetStudentById(studentId);
        return _studentRepository.Delete(studentId);
        
    }

    public Student GetStudentById(long studentId)
    {
        return _studentRepository.GetById(studentId)
               ?? throw new UserValidationException("Student nije pronađen.");
    }

   

}
