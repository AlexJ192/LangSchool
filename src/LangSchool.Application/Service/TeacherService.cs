using System.Text.RegularExpressions;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Service;

public class TeacherService
{
    private ITeacherRepository _teacherRepository;

    public TeacherService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }
    
    public void CreateTeacher(Teacher teacher)
    { 
        if (_teacherRepository.GetByEmail(teacher.EmailAddress) != null) 
            throw new Exception("Teacher already exists");
        _teacherRepository.Add(teacher);
    }

    public void UpdateTeacher(Teacher updatedTeacher)
    {
        var existingTeacher = _teacherRepository.GetByEmail(updatedTeacher.EmailAddress);
        
        if(existingTeacher == null)
            throw new Exception("Teacher not found");
        
        _teacherRepository.Update(updatedTeacher);
    }

    public void DeleteTeacher(Teacher teacher)
    { 
        _teacherRepository.Delete(teacher);
    }
}