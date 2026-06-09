using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Console.Views;

namespace LangSchool.Console;

class Program
{
    static void Main()
    {
        var courseQueryService = new CourseQueryService();
        var teacherService = new TeacherService(new TeacherDbRepository());
        var courses = courseQueryService.GetAllCourses();
        GenericTable<CourseDisplayDto>.Draw(courses, "SVI KURSEVI");
        var teachers = teacherService.GetAllTeachers();
        GenericTable<Teacher>.Draw(teachers, "SVI PREDAVAČI");
        System.Console.WriteLine("\nPritisnite bilo koji taster za izlaz");
        System.Console.ReadKey();
    }
}
