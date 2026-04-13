using System.Text.RegularExpressions;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Service;

public class TeacherService
{
    private readonly ITeacherRepository _teacherRepository;
    
    public TeacherService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }
    
    public void ValidateTeacher(Teacher teacher)
    {
        if (!Regex.IsMatch(teacher.EmailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new Exception("Nevazeci email!");
        
        if(!Regex.IsMatch(teacher.Name,@"^[a-zA-Z]+$"))
            throw new Exception("Nevazece ime!");
        
        if(!Regex.IsMatch(teacher.Surname,@"^[a-zA-Z]+$"))
            throw new Exception("Nevazece prezime!");
        
        if(teacher.DateOfBirth > DateTime.Now)
            throw new Exception("Datum rodjenja ne moze biti u buducnosti!");
        
        if(DateTime.Now.Year - teacher.DateOfBirth.Year < 18)
            throw new Exception("Predavac mora imati najmanje 18 godina!");
        
        if(teacher.Password.Length < 6)
            throw new Exception("Lozinka mora najmanje imati 6 karaktera!");
        
        string cleanedPhone = teacher.PhoneNumber.Replace("+", "").Replace("-", "").Replace(" ", "");
        if (!Regex.IsMatch(cleanedPhone, @"^\d{8,15}$"))
            throw new Exception("Nevazeci broj telefona!");
    }
    
    public void CreateTeacher(Teacher teacher)
    { 
        ValidateTeacher(teacher);
        
        if (_teacherRepository.GetByEmail(teacher.EmailAddress) != null) 
            throw new Exception("Predavac vec postoji!");
        _teacherRepository.Add(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        ValidateTeacher(teacher);
        
        Teacher? existingTeacher = _teacherRepository.GetById(teacher.Id);
        
        if(existingTeacher == null)
            throw new Exception("Predavac nije pronadjen");

        if (existingTeacher.EmailAddress != teacher.EmailAddress)
        {
            Teacher? teacherWithSameEmail = _teacherRepository.GetByEmail(teacher.EmailAddress);
        
            if(teacherWithSameEmail != null)
                throw new Exception("Email vec postoji! Izaberite drugi email!");
        }
        
        _teacherRepository.Update(teacher);
    }

    public void DeleteTeacher(Teacher teacher)
    {
        bool hasActiveCourse = _teacherRepository.HasActiveCourse(teacher);
        bool hasExamSessions = _teacherRepository.HasExamCourse(teacher);
        if (!hasActiveCourse  && !hasExamSessions)
            _teacherRepository.Delete(teacher);
        else if(hasActiveCourse)
            throw new Exception("Predavac ima bar jedan aktivan kurs! Ne mozete ga obrisati!");
        else if(hasExamSessions)
            throw new Exception("Predavac ima termin ispita! Ne mozete ga obrisati!");
    }

    public List<Teacher> GetAllTeachers()
    {
        return _teacherRepository.GetAllTeachers();
    }
}