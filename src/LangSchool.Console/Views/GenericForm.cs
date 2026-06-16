using System.Reflection;
using LangSchool.Application.Domain;

namespace LangSchool.Console.Views
{
    using System;

    public class GenericForm<T> where T : new()
    {
        private readonly T _entity;
        private readonly bool _isEditMode;
        private readonly HashSet<string> _readOnlyProperties = new HashSet<string>();

        public GenericForm(T initialData, HashSet<string>? readOnlyProperties = null, bool isEditMode = false)
        {
            _isEditMode = isEditMode;
            _entity = initialData;
            if (readOnlyProperties is not null)
            {
                _readOnlyProperties = readOnlyProperties;
            }
            _readOnlyProperties.Add("Id");
        }

        public T Show()
        {
            var properties = ReflectionHelper.GetPropertiesForDisplay<T>();

            if (!properties.Any() || properties.All(p => _readOnlyProperties.Contains(p.Name)))
            {
                Console.WriteLine($"Ne postoje svojstva za uređivanje za tip {typeof(T).Name}.");
                return _entity;
            }

            Console.Clear();
            var typeName = typeof(T).Name;
            if (typeName.EndsWith("InputDto"))
            {
                typeName = typeName.Substring(0, typeName.Length - "InputDto".Length);
            }
            Console.WriteLine($"--- {(_isEditMode ? "PROMENI" : "DODAJ")} {typeName.ToUpper()} ---\n");

            foreach (var prop in properties)
            {
                if (ReflectionHelper.IsComplexType(prop))
                {
                    DisplayComplexProperty(prop);
                    continue;
                }

                if (_readOnlyProperties.Contains(prop.Name))
                {
                    continue;
                }

                EditPrimitiveProperty(prop);
            }

            Console.WriteLine("\nPritisnite ESC za otkazivanje ili bilo koji drugi taster za potvrdu.");
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Escape)
            {
                Console.WriteLine("Akcija otkazana. Vraćam se na prethodni meni.");
                return _entity;
            }

            return _entity;
        }

        private void DisplayComplexProperty(PropertyInfo prop)
        {
            object? value = prop.GetValue(_entity);
            string displayValue = ReflectionHelper.GetComplexDisplayValue(value, prop);
            Console.WriteLine($"{prop.Name} (read‑only): {displayValue}");
        }

        private void EditPrimitiveProperty(PropertyInfo prop)
        {
            object? currentValue = prop.GetValue(_entity);
            string displayValue = currentValue?.ToString() ?? "";
            Type actualType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            string formatHint = "";
            if (actualType == typeof(DateTime))
            {
                formatHint = " (dd.MM.yyyy HH:mm)";
                if (currentValue is DateTime dt)
                    displayValue = dt.ToString("dd.MM.yyyy HH:mm");
                else
                    displayValue = "";
            }
            else if (actualType == typeof(DateOnly))
            {
                formatHint = " (dd.MM.yyyy)";
                if (currentValue is DateOnly d)
                    displayValue = d.ToString("dd.MM.yyyy");
                else
                    displayValue = "";
            }
            else if (actualType == typeof(ClassDays))
                formatHint = " (npr. pon sre)";

            Console.Write($"{prop.Name} [{displayValue}]{formatHint}: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            while (true)
            {
                try
                {
                    object converted = ConvertValue(input, prop.PropertyType);
                    prop.SetValue(_entity, converted);
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Neispravan unos za {prop.Name}: {ex.Message}. Pokušajte ponovo.");
                    Console.Write($"{prop.Name} [{displayValue}]{formatHint}: ");
                    input = Console.ReadLine();
                }
            }
        }

        private static object ConvertValue(string input, Type targetType)
        {
            Type actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (actualType == typeof(string))
                return input;
            if (actualType == typeof(int))
                return int.Parse(input);
            if (actualType == typeof(long))
                return long.Parse(input);
            if (actualType == typeof(short))
                return short.Parse(input);
            if (actualType == typeof(double))
                return double.Parse(input);
            if (actualType == typeof(float))
                return float.Parse(input);
            if (actualType == typeof(decimal))
                return decimal.Parse(input);
            if (actualType == typeof(bool))
                return bool.Parse(input);
            if (actualType == typeof(DateTime))
                return DateTime.ParseExact(input, "dd.MM.yyyy HH:mm", null);
            if (actualType == typeof(DateOnly))
                return DateOnly.ParseExact(input, "dd.MM.yyyy", null);
            if (actualType == typeof(ClassDays))
                return ParseClassDays(input);
            if (actualType.IsEnum)
                return Enum.Parse(actualType, input, true);

            throw new NotSupportedException($"Tip {actualType.Name} nije podržan za unos.");
        }

        private static ClassDays ParseClassDays(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return ClassDays.None;
            input = input.Trim();

            if (int.TryParse(input, out int numericValue))
            {
                return (ClassDays)numericValue;
            }

            var result = ClassDays.None;
            var parts = input.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var cleaned = part.Trim().ToLowerInvariant();
                var day = cleaned switch
                {
                    "monday" or "mon" => ClassDays.Monday,
                    "tuesday" or "tue" => ClassDays.Tuesday,
                    "wednesday" or "wed" => ClassDays.Wednesday,
                    "thursday" or "thu" => ClassDays.Thursday,
                    "friday" or "fri" => ClassDays.Friday,
                    "saturday" or "sat" => ClassDays.Saturday,
                    "sunday" or "sun" => ClassDays.Sunday,

                    "ponedeljak" or "pon" => ClassDays.Monday,
                    "utorak" or "uto" => ClassDays.Tuesday,
                    "sreda" or "sre" => ClassDays.Wednesday,
                    "četvrtak" or "cet" or "čet" => ClassDays.Thursday,
                    "petak" or "pet" => ClassDays.Friday,
                    "subota" or "sub" => ClassDays.Saturday,
                    "nedelja" or "ned" => ClassDays.Sunday,

                    "1" => ClassDays.Monday,
                    "2" => ClassDays.Tuesday,
                    "4" => ClassDays.Wednesday,
                    "8" => ClassDays.Thursday,
                    "16" => ClassDays.Friday,
                    "32" => ClassDays.Saturday,
                    "64" => ClassDays.Sunday,

                    _ => ClassDays.None
                };
                result |= day;
            }
            return result;
        }
    }
}
