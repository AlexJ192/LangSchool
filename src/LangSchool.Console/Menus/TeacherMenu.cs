using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.DTOs.ExamSession;
using LangSchool.Application.Services.Mappers;
using LangSchool.Console.Views;


namespace LangSchool.Console.Menus;

public static class TeacherMenu
{
    public static void Show(long userId)
    {
        var courseCsvRepository = new CourseCsvRepository();
        var courseQueryService = new CourseQueryService();
        var courseService = new CourseService(courseCsvRepository);
        var examSessionService = new ExamSessionService(courseCsvRepository);

        bool exit = false;
        while (!exit)
        {
            System.Console.Clear();
            System.Console.WriteLine("--------------------------------------------------------------------------");
            System.Console.WriteLine("                         Predavac meni                                 ");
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
                    var courses = courseQueryService.GetCoursesByTeacher(userId);
                    MenuHelpers.DisplayTable(courses, "Moji kursevi", "Nemate nijedan kurs.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "2": 
                    var newCourseDto = new CourseInputDto { TeacherId = userId };
                    var filledCourse = new FormBuilder<CourseInputDto>(newCourseDto)
                        .ReadOnly(nameof(CourseInputDto.Id))
                        .ReadOnly(nameof(CourseInputDto.TeacherId))
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => courseService.CreateCourse(filledCourse),
                        "Kurs je uspešno dodat.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "3": 
                    var teacherCourses = courseQueryService.GetCoursesByTeacher(userId);
                    MenuHelpers.DisplayTable(teacherCourses, "Izaberite kurs za izmenu");
                    var selectedCourse = MenuHelpers.SelectById(teacherCourses);
                    if (selectedCourse == null)
                    {
                        MenuHelpers.WaitForEnter();
                        break;
                    }
                    var updateDto = CourseMapper.ToInputDto(selectedCourse);
                    var updated = new FormBuilder<CourseInputDto>(updateDto)
                        .ReadOnly(nameof(CourseInputDto.Id))
                        .ReadOnly(nameof(CourseInputDto.TeacherId))
                        .EditMode()
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => courseService.UpdateCourse(updated),
                        "Kurs je uspešno izmenjen.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "4": 
                    var activeCourses = courseQueryService.GetCoursesByTeacher(userId)
                        .Where(c => c.Status != CourseStatus.Cancelled).ToList();
                    MenuHelpers.DisplayTable(activeCourses, "Aktivni kursevi", "Nema aktivnih kurseva za otkazivanje.");
                    var cancelCourse = MenuHelpers.SelectById(activeCourses);
                    if (cancelCourse == null || !MenuHelpers.Confirm($"Otkaži ovaj kurs?"))
                        break;
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => courseService.CancelCourse(cancelCourse.Id),
                        "Kurs je otkazan.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "5": 
                    var allCourses = courseQueryService.GetCoursesByTeacher(userId);
                    MenuHelpers.DisplayTable(allCourses, "Svi kursevi", "Nemate nijedan kurs za brisanje.");
                    var deleteCourse = MenuHelpers.SelectById(allCourses);
                    if (deleteCourse == null || !MenuHelpers.Confirm($"Obrisati ovaj kurs?"))
                        break;
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => courseService.DeleteCourse(deleteCourse.Id),
                        "Kurs je obrisan.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "6": 
                    var exams = examSessionService.GetByTeacherId(userId);
                    MenuHelpers.DisplayTable(exams, "Moji ispitni termini", "Nemate nijedan ispitni termin.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "7": 
                    var newExamDto = new ExamSessionInputDto { TeacherId = userId };
                    var filledExam = new FormBuilder<ExamSessionInputDto>(newExamDto)
                        .ReadOnly(nameof(ExamSessionInputDto.Id))
                        .ReadOnly(nameof(ExamSessionInputDto.TeacherId))
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => examSessionService.Create(filledExam),
                        "Ispitni termin je uspešno dodat.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "8": 
                    var myExams = examSessionService.GetByTeacherId(userId);
                    MenuHelpers.DisplayTable(myExams, "Izaberite termin za izmenu");
                    var selectedExam = MenuHelpers.SelectById(myExams);
                    if (selectedExam == null) break;
                    var editExamDto = new ExamSessionInputDto
                    {
                        Id = selectedExam.Id,
                        TeacherId = selectedExam.TeacherId,
                        Language = selectedExam.Language,
                        LanguageLevel = selectedExam.LanguageLevel,
                        ExamDateTime = selectedExam.ExamDateTime,
                        MaxStudents = selectedExam.MaxStudents,
                        Status = selectedExam.Status
                    };
                    var updatedExam = new FormBuilder<ExamSessionInputDto>(editExamDto)
                        .ReadOnly(nameof(ExamSessionInputDto.Id))
                        .ReadOnly(nameof(ExamSessionInputDto.TeacherId))
                        .EditMode()
                        .Show();
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => examSessionService.Update(updatedExam),
                        "Ispitni termin je izmenjen.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "9": 
                    var activeExams = examSessionService.GetByTeacherId(userId)
                        .Where(e => e.Status != ExamSessionStatus.Cancelled).ToList();
                    MenuHelpers.DisplayTable(activeExams, "Aktivni termini", "Nema aktivnih termina za otkazivanje.");
                    var cancelExam = MenuHelpers.SelectById(activeExams);
                    if (cancelExam == null || !MenuHelpers.Confirm($"Otkaži termin za {cancelExam.ExamDateTime:dd.MM.yyyy HH:mm}?"))
                        break;
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => examSessionService.Cancel(cancelExam.Id),
                        "Termin je otkazan.");
                    MenuHelpers.WaitForEnter();
                    break;

                case "10": 
                    var allExams = examSessionService.GetByTeacherId(userId);
                    MenuHelpers.DisplayTable(allExams, "Svi termini", "Nema termina za brisanje.");
                    var deleteExam = MenuHelpers.SelectById(allExams);
                    if (deleteExam == null || !MenuHelpers.Confirm($"Obrisati termin za {deleteExam.ExamDateTime:dd.MM.yyyy HH:mm}?"))
                        break;
                    MenuHelpers.ExecuteWithErrorHandling(
                        () => examSessionService.Delete(deleteExam.Id),
                        "Termin je obrisan.");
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
