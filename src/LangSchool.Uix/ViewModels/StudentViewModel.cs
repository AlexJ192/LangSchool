using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class StudentViewModel : BaseViewModel
{
    private static StudentService? _studentService;
    public List<Student> Students { get; set; } = new();
    public Student? SelectedStudent { get; set; }

    public StudentViewModel(StudentService? studentService)
    {
        _studentService =  studentService;
    }

    public void LoadBlockedStudents()
    {
        Students = _studentService.GetAllStudents().Where(s => s.IsBlocked).ToList();
    }
}