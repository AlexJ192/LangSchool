using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Console.NonprimitiveAttributes;
using LangSchool.Console.Views;

namespace LangSchool.Console.Menus;

public static class DirectorMenu
{
    public static void Show(long userId)
    {
        bool exit = false;

        while (!exit)
        {
            System.Console.Clear();
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine($"                         Direktor meni                                 ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine("    1. Pregled svih predavača                                       ");
            System.Console.WriteLine("    2. Dodaj novog predavača                                                 ");
            System.Console.WriteLine("    3. Izmeni predavača                                                  ");
            System.Console.WriteLine("    4. Obriši predavača                                                    ");
            System.Console.WriteLine("    5. Oslobodi predavača                                                    ");
            System.Console.WriteLine("    6. Pametni odabir predavača kursa                                  ");
            System.Console.WriteLine("    7. Pametni odabir ispitivača na ispitu                                       ");
            System.Console.WriteLine("    8. Primer rada sa neprimitivnim tipovima prilikom generisanja tabela za prikaz ");
            System.Console.WriteLine("    0. Odjava                                                         ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.Write("\n>>>> ");
            string? choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var teacherService = new TeacherService(new TeacherDbRepository());
                    var teachers = teacherService.GetAllTeachers();
                    if (teachers.Any()) GenericTable<Teacher>.Draw(teachers, "Svi predavači");
                    else System.Console.WriteLine("Nema predavača u sistemu.");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "2":
                    System.Console.WriteLine("\nDodaj novog predavača");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "3":
                    System.Console.WriteLine("\nIzmeni predavača  ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "4":
                    System.Console.WriteLine("\nObriši predavača ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "5":
                    System.Console.WriteLine("\nOslobodi predavača ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "6":
                    System.Console.WriteLine("\nPametni odabir predavača kursa ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "7":
                    System.Console.WriteLine("\nPametni odabir ispitivača na ispitu");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "8":
                    System.Console.WriteLine("\nDemonstracija rada tabela sa složenim tipovima");
                    var demoCourses = new List<DemoCourse> {
                        new DemoCourse { Id = 1, Name = "Engleski A1", DurationInWeeks = 8, Teacher = new DemoTeacher { Id = 101, FirstName = "Jovana", LastName = "Jovanovic" } },
                        new DemoCourse { Id = 2, Name = "Nemacki B1", DurationInWeeks = 6, Teacher = new DemoTeacher { Id = 102, FirstName = "Nikola", LastName = "Nikolic" } },
                        new DemoCourse { Id = 3, Name = "Francuski A2", DurationInWeeks = 4, Teacher = new DemoTeacher { Id = 103, FirstName = "Ana", LastName = "Anic" } }
                    };
                    GenericTable<DemoCourse>.Draw(demoCourses, "Test primer Kursevi");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    System.Console.WriteLine("\nIzbarali ste nepostojeću opciju");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
            }
        }
    }
}