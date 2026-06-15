using LangSchool.Console.Views;

namespace LangSchool.Console.Menus
{
    using System;

    public static class MenuHelpers
    {
        public static void DisplayTable<T>(IEnumerable<T> items, string title, string emptyMessage = "Nema podataka za prikaz.")
        {
            if (items.Any())
                GenericTable<T>.Draw(items, title);
            else
                Console.WriteLine(emptyMessage);
        }

        public static T? SelectById<T>(IEnumerable<T> items, string prompt = "Unesite ID: ", Func<T, string>? displayName = null)
            where T : class
        {
            var list = items.ToList();
            if (!list.Any())
            {
                Console.WriteLine("Lista je prazna.");
                return null;
            }

            Console.Write(prompt);
            if (!long.TryParse(Console.ReadLine(), out long id))
            {
                Console.WriteLine("Neispravan ID.");
                return null;
            }

            var selected = list.FirstOrDefault(item => GetId(item) == id);
            if (selected == null)
                Console.WriteLine("Entitet nije pronađen.");
            return selected;
        }

        public static bool Confirm(string message)
        {
            Console.Write($"{message} (d/n): ");
            return Console.ReadLine()?.Trim().ToLower() == "d";
        }

        public static void WaitForEnter(bool clear = false)
        {
            Console.WriteLine("\nPritisnite enter za nastavak");
            Console.ReadKey();
            if (clear) Console.Clear();
        }

        public static void ExecuteWithErrorHandling(Action action, string successMessage, string errorPrefix = "Greška")
        {
            try
            {
                action();
                Console.WriteLine(successMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{errorPrefix}: {ex.Message}");
            }
        }

        public static T ShowForm<T>(T initialData, params string[] readOnlyProperties) where T : new()
        {
            var builder = new FormBuilder<T>().WithInitialData(initialData);
            foreach (var prop in readOnlyProperties)
                builder.ReadOnly(prop);
            return builder.Show();
        }

        private static long GetId<T>(T entity)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) throw new InvalidOperationException("Entity nema Id svojstvo.");
            return Convert.ToInt64(prop.GetValue(entity));
        }
    }
}
