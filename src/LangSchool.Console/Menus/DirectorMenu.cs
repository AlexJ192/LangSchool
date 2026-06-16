using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.Application.Services.Mappers;
using LangSchool.Console.NonprimitiveAttributes;
using LangSchool.Console.Views;

namespace LangSchool.Console.Menus;

public static class DirectorMenu
{
    public static void Show(long userId)
    {
        var teacherService = new TeacherService(new TeacherDbRepository());

        bool exit = false;
        while (!exit)
        {
            System.Console.Clear();
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine("                         Direktor meni                                 ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine("    1. Pregled svih predavača                                       ");
            System.Console.WriteLine("    2. Dodaj novog predavača                                                 ");
            System.Console.WriteLine("    3. Izmeni predavača                                                  ");
            System.Console.WriteLine("    4. Obriši predavača                                                    ");
            System.Console.WriteLine("    5. Primer rada sa neprimitivnim tipovima prilikom generisanja tabela za prikaz ");
            System.Console.WriteLine("    0. Odjava                                                         ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.Write("\n>>>> ");
            string? choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var teachers = teacherService.GetAllTeachers();
                    MenuHelpers.DisplayTable(teachers, "Svi predavači", "Nema predavača u sistemu.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "2": // Dodaj predavača
                    var newDto = new TeacherInputDto
                    {
                        DateAdded = DateTime.Now,
                    };
                    var filledDto = new FormBuilder<TeacherInputDto>(newDto)
                        .ReadOnly(nameof(TeacherInputDto.Id))
                        .ReadOnly(nameof(TeacherInputDto.DateAdded))
                        .ReadOnly(nameof(TeacherInputDto.Password))
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => teacherService.CreateTeacher(filledDto),
                        "Predavač je uspešno dodat.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "3": // Izmeni predavača
                    var allTeachers = teacherService.GetAllTeachers();
                    MenuHelpers.DisplayTable(allTeachers, "Izaberite predavača za izmenu");
                    var selected = MenuHelpers.SelectById(allTeachers);
                    if (selected == null)
                    {
                        MenuHelpers.WaitForEnter();
                        break;
                    }
                    var editDto = TeacherMapper.MapToDto(selected);
                    var updatedDto = new FormBuilder<TeacherInputDto>(editDto)
                        .ReadOnly(nameof(TeacherInputDto.Id))
                        .ReadOnly(nameof(TeacherInputDto.DateAdded))
                        .ReadOnly(nameof(TeacherInputDto.Password))
                        .EditMode()
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => teacherService.UpdateTeacher(updatedDto),
                        "Predavač je izmenjen.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "4": // Obriši predavača (soft delete)
                    var activeTeachers = teacherService.GetAllTeachers().Where(t => !t.IsDeleted).ToList();
                    MenuHelpers.DisplayTable(activeTeachers, "Aktivni predavači", "Nema aktivnih predavača za brisanje.");
                    var deleteTeacher = MenuHelpers.SelectById(activeTeachers);
                    if (deleteTeacher == null || !MenuHelpers.Confirm($"Obrisati predavača '{deleteTeacher.Name} {deleteTeacher.Surname}'?"))
                        break;
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => teacherService.DeleteTeacher(deleteTeacher.Id),
                        "Predavač je obrisan.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "5":
                    System.Console.WriteLine("\nDemonstracija rada tabela sa složenim tipovima");
                    var demoCourses = new List<DemoCourse> {
                        new DemoCourse { Id = 1, Name = "Engleski A1", DurationInWeeks = 8, Teacher = new DemoTeacher { Id = 101, FirstName = "Jovana", LastName = "Jovanovic" } },
                        new DemoCourse { Id = 2, Name = "Nemacki B1", DurationInWeeks = 6, Teacher = new DemoTeacher { Id = 102, FirstName = "Nikola", LastName = "Nikolic" } },
                        new DemoCourse { Id = 3, Name = "Francuski A2", DurationInWeeks = 4, Teacher = new DemoTeacher { Id = 103, FirstName = "Ana", LastName = "Anic" } }
                    };
                    GenericTable<DemoCourse>.Draw(demoCourses, "Test primer Kursevi");
                    MenuHelpers.WaitForEnter();
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    System.Console.WriteLine("\nIzabrali ste nepostojeću opciju");
                    MenuHelpers.WaitForEnter();
                    break;
            }
        }
    }
}
