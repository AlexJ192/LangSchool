namespace LangSchool.Application.Domain;

//Bitmask represents which days of the week a course is being held
//In database multiple days will be added in the following way Wednesday|Friday will be 20
[Flags]
public enum ClassDays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64
}

public static class ClassDaysExtensions
{
    public static ClassDays ToClassDays(this DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => ClassDays.Monday,
        DayOfWeek.Tuesday => ClassDays.Tuesday,
        DayOfWeek.Wednesday => ClassDays.Wednesday,
        DayOfWeek.Thursday => ClassDays.Thursday,
        DayOfWeek.Friday => ClassDays.Friday,
        DayOfWeek.Saturday => ClassDays.Saturday,
        DayOfWeek.Sunday => ClassDays.Sunday,
        _ => ClassDays.None
    };
    public static string ToDisplayString(this ClassDays days)
    {
        var dayNames = new List<string>();
        if (days.HasFlag(ClassDays.Monday)) dayNames.Add("Ponedeljak");
        if (days.HasFlag(ClassDays.Tuesday)) dayNames.Add("Utorak");
        if (days.HasFlag(ClassDays.Wednesday)) dayNames.Add("Sreda");
        if (days.HasFlag(ClassDays.Thursday)) dayNames.Add("Četvrtak");
        if (days.HasFlag(ClassDays.Friday)) dayNames.Add("Petak");
        if (days.HasFlag(ClassDays.Saturday)) dayNames.Add("Subota");
        if (days.HasFlag(ClassDays.Sunday)) dayNames.Add("Nedelja");
        return dayNames.Count == 0 ? "-" : string.Join(", ", dayNames);
    }

    public static ClassDays DisplayStringToClassDays(string displayString)
    {
        if (string.IsNullOrWhiteSpace(displayString) || displayString == "-")
            return ClassDays.None;

        ClassDays result = ClassDays.None;

        foreach (var day in displayString.Split(',', StringSplitOptions.TrimEntries))
        {
            result |= day switch
            {
                "Ponedeljak" => ClassDays.Monday,
                "Utorak" => ClassDays.Tuesday,
                "Sreda" => ClassDays.Wednesday,
                "Četvrtak" => ClassDays.Thursday,
                "Petak" => ClassDays.Friday,
                "Subota" => ClassDays.Saturday,
                "Nedelja" => ClassDays.Sunday,
                _ => throw new ArgumentException($"Unknown day: {day}")
            };
        }

        return result;
    }
    public static bool Contains(this ClassDays days, ClassDays day)=>(days & day) != 0;
    public static int CountDays(this ClassDays days)
    {
        int count = 0;
        if (days.HasFlag(ClassDays.Monday)) count++;
        if (days.HasFlag(ClassDays.Tuesday)) count++;
        if (days.HasFlag(ClassDays.Wednesday)) count++;
        if (days.HasFlag(ClassDays.Thursday)) count++;
        if (days.HasFlag(ClassDays.Friday)) count++;
        if (days.HasFlag(ClassDays.Saturday)) count++;
        if (days.HasFlag(ClassDays.Sunday)) count++;
        return count;
    }
}