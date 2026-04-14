using System.Text.RegularExpressions;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Application.Service;

public class TeacherService : UserService
{
    private readonly ITeacherRepository _teacherRepository;
    
    public TeacherService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public void ValidateTeacher(Teacher teacher)
    {
        ValidateUser(teacher);
        
        if (string.IsNullOrWhiteSpace(teacher.Id.ToString()))
            throw new Exception("Unesite Id predavaca!");
        
        if (string.IsNullOrWhiteSpace(teacher.Language))
            throw new Exception("Jezik je obavezno polje!");
        
        if (teacher.LanguageLevel != LanguageLevel.A1 && teacher.LanguageLevel != LanguageLevel.A2 &&
            teacher.LanguageLevel != LanguageLevel.B1 && teacher.LanguageLevel != LanguageLevel.B2 &&
            teacher.LanguageLevel != LanguageLevel.C1 && teacher.LanguageLevel != LanguageLevel.C2)
            throw new Exception("Izaberite nivo jezika!");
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