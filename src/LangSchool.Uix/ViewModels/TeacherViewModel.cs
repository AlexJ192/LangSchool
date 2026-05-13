using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class TeacherViewModel
{
    private static TeacherService? _teacherService;
    
    private static TeacherService GetTeacherService()
    {
        _teacherService ??= new TeacherService(new TeacherDbRepository());
        return _teacherService;
    }
    
    public static void LoadAllTeachers(ObservableCollection<Teacher> teachers)
    {
        List<Teacher> allTeachers = GetTeacherService().GetAllTeachers();
        teachers.Clear();
        foreach (Teacher teacher in allTeachers)
            teachers.Add(teacher);
    }
}