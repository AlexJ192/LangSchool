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
            throw new Exception("Unesite Id predavača!");

        if (string.IsNullOrWhiteSpace(teacher.Language))
            throw new Exception("Jezik je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(teacher.LanguageLevel))
            throw new Exception("Nivo jezika je obavezno polje!");

        List<string> languages = teacher.Language.Split(',').Select(l => l.Trim()).ToList();
        List<string> languageLevels = teacher.LanguageLevel.Split(',').Select(l => l.Trim().ToUpper()).ToList();
        
        if (languages.Count != languageLevels.Count)
            throw new Exception($"Broj jezika ({languages.Count}) mora biti jednak broju nivoa ({languageLevels.Count})!");
        
        var validLevels = new[] { "A1", "A2", "B1", "B2", "C1", "C2" };
        foreach (string languageLevel in languageLevels)
        {
            if (!validLevels.Contains(languageLevel))
                throw new Exception($"Nevažeći nivo: {languageLevel}. Dozvoljeni nivoi: A1, A2, B1, B2, C1, C2");
        }
    }
    
    public void CreateTeacher(Teacher teacher)
    { 
        ValidateTeacher(teacher);

        if (_teacherRepository.GetByEmail(teacher.EmailAddress) != null)
            throw new Exception("Predavač vec postoji!");
        _teacherRepository.Insert(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        ValidateTeacher(teacher);
        
        Teacher? existingTeacher = _teacherRepository.GetById(teacher.Id);

        if (existingTeacher == null)
            throw new Exception("Predavač nije pronađen");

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
        else if (hasActiveCourse)
            throw new Exception("Predavač ima bar jedan aktivan kurs! Ne možete ga obrisati!");
        else if (hasExamSessions)
            throw new Exception("Predavač ima termin ispita! Ne možete ga obrisati!");
    }

    public List<Teacher> GetAllTeachers()
    {
        return _teacherRepository.GetAllTeachers();
    }
}