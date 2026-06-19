using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
namespace LangSchool.Console.Menus;

public static class MainMenu
{
    public static void Show()
    {
        bool exit = false;
        while (!exit)
        {
            System.Console.Clear();
            System.Console.WriteLine("----------------------------------------");
            System.Console.WriteLine("         Dobrodosli u Langshool         ");
            System.Console.WriteLine("----------------------------------------");
            System.Console.WriteLine("                PRIJAVA                 ");
            System.Console.WriteLine("----------------------------------------");
            System.Console.WriteLine("Unesite email: ");
            string? email = System.Console.ReadLine();
            System.Console.WriteLine("Unesite lozinku: ");
            string? password = System.Console.ReadLine();
            System.Console.WriteLine("----------------------------------------");
            var userRepo = new UserDbRepository();
            var authResult = userRepo.AuthenticateUser(email ?? "", password ?? "");
            if (authResult == null) {
                System.Console.WriteLine("\nUneli ste neispravan email ili lozinku");
                System.Console.WriteLine("Pokusajte ponovo");
                System.Console.WriteLine("Pritisnite bilo koji taster za pvratak na meni");
                System.Console.ReadKey();
                continue;
            }
            var (userId, role, isDeleted, isBlocked) = authResult.Value;
            if (isDeleted || isBlocked) {
                System.Console.WriteLine("\nVaš nalog je deaktiviran. Kontaktirajte administraciju.");
                System.Console.WriteLine("Pritisnite bilo koji taster za povratak na prijavu");
                System.Console.ReadKey();
                continue;
            }
            switch (role) {
                case Role.Teacher:
                    TeacherMenu.Show(userId);
                    break;
                case Role.Director:
                    DirectorMenu.Show(userId);
                    break;
                default:
                    System.Console.WriteLine("\nTrenutno nemate nalog za aplikaciju.");
                    System.Console.WriteLine("Pritisnite bilo koji taster za izlaz");
                    System.Console.ReadKey();
                    break;
            }
        }
    }
}
