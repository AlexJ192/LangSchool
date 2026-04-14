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

        if (!Regex.IsMatch(teacher.Name, @"^[a-zA-Z]+$"))
            throw new Exception("Nevazece ime!");

        if (!Regex.IsMatch(teacher.Surname, @"^[a-zA-Z]+$"))
            throw new Exception("Nevazece prezime!");

        if (teacher.DateOfBirth > DateTime.Now)
            throw new Exception("Datum rodjenja ne moze biti u buducnosti!");

        if (DateTime.Now.Year - teacher.DateOfBirth.Year < 18)
            throw new Exception("Predavac mora imati najmanje 18 godina!");

        if (teacher.Password.Length < 6)
            throw new Exception("Lozinka mora najmanje imati 6 karaktera!");

        string cleanedPhone = teacher.PhoneNumber.Replace("+", "").Replace("-", "").Replace(" ", "");
        if (!Regex.IsMatch(cleanedPhone, @"^\d{8,15}$"))
            throw new Exception("Nevazeci broj telefona!");

        if (string.IsNullOrWhiteSpace(teacher.Id.ToString()))
            throw new Exception("Unesite Id predavaca!");

        if (string.IsNullOrWhiteSpace(teacher.Name))
            throw new Exception("Ime je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.Surname))
            throw new Exception("Prezime je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.PhoneNumber))
            throw new Exception("Telefon je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.EmailAddress))
            throw new Exception("Email je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.Password))
            throw new Exception("Lozinka je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.Language))
            throw new Exception("Jezik je obavezno polje!");
        
        if (teacher.Gender != Gender.Male && teacher.Gender != Gender.Female && teacher.Gender != Gender.Other)
            throw new Exception("Izaberite pol!");
        
        if (teacher.LanguageLevel != LanguageLevel.A1 && teacher.LanguageLevel != LanguageLevel.A2 &&
            teacher.LanguageLevel != LanguageLevel.B1 && teacher.LanguageLevel != LanguageLevel.B2 &&
            teacher.LanguageLevel != LanguageLevel.C1 && teacher.LanguageLevel != LanguageLevel.C2)
            throw new Exception("Izaberite nivo jezika!");
        
        if (teacher.DateOfBirth == DateTime.MinValue)
            throw new Exception("Datum rodjenja je obavezno polje!");
    }
    
    public void CreateTeacher(Teacher teacher)
    { 
        ValidateTeacher(teacher);
        
        if (_teacherRepository.GetByEmail(teacher.EmailAddress) != null) 
            throw new Exception("Predavac vec postoji!");
        _teacherRepository.Insert(teacher);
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