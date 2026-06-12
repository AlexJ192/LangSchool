using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Console.Views;

namespace LangSchool.Console.Menus;

public static class TeacherMenu
{
    public static void Show(long userId)
    {
        bool exit = false;

        while (!exit)
        {
            System.Console.Clear();
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine($"                         Predavac meni                                 ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine("    1. Pregled svih kurseva                                       ");
            System.Console.WriteLine("    2. Dodaj novi kurs                                                 ");
            System.Console.WriteLine("    3. Izmeni kurs                                                  ");
            System.Console.WriteLine("    4. Otkaži kurs                                                    ");
            System.Console.WriteLine("    5. Obriši kurs                                                    ");
            System.Console.WriteLine("    6. Pregled svih ispitnih termina                                  ");
            System.Console.WriteLine("    7. Dodaj novi ispitni termin                                      ");
            System.Console.WriteLine("    8. Izmeni ispitni termin                                        ");
            System.Console.WriteLine("    9. Otkaži ispitni termin                                          ");
            System.Console.WriteLine("    10. Obriši ispitni termin                                         ");
            System.Console.WriteLine("    0. Odjava                                                         ");
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.Write("\n>>>> ");
            string? choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var courseQueryService = new CourseQueryService();
                    var courses = courseQueryService.GetCoursesByTeacher(userId);
                    if (courses.Any()) GenericTable<CourseDisplayDto>.Draw(courses, "Moji kursevi");
                    else System.Console.WriteLine("Nemate nijedan kurs.");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "2":
                    System.Console.WriteLine("\nDodaj novi kurs");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "3":
                    System.Console.WriteLine("\nIzmeni kurs ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "4":
                    System.Console.WriteLine("\nOtkaži kurs ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "5":
                    System.Console.WriteLine("\nObriši kurs");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "6":
                    System.Console.WriteLine("\nPregled svih ispitnih termina ");
                    var examSessionService = new ExamSessionService();
                    var exams = examSessionService.GetByTeacherId(userId);
                    if (exams.Any()) GenericTable<ExamSession>.Draw(exams, "Moji ispitni termini");
                    else System.Console.WriteLine("Nemate nijedan ispitni termin.");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "7":
                    System.Console.WriteLine("\nDodaj novi ispitni termin");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "8":
                    System.Console.WriteLine("\nIzmeni ispitni termin ");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "9":
                    System.Console.WriteLine("\nOtkaži ispitni termin");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "10":
                    System.Console.WriteLine("\n Obriši ispitni termin");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    System.Console.WriteLine("\nIzbarali ste nepostojecu opciju");
                    System.Console.WriteLine("\nPritisnite enter za nastavak");
                    System.Console.ReadKey();
                    break;
            }
        }
    }
}