using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class EducationLevelViewModel : BaseViewModel
{
    public static string ToString(EducationLevel level)
    {
        return level switch
        {
            EducationLevel.PrimarySchool => "Osnovna skola",
            EducationLevel.HighSchool => "Srednja skola",
            EducationLevel.College => "Fakultet",
            EducationLevel.Master => "Master",
            EducationLevel.Doctorate => "Doktorat",
            _ => level.ToString()
        };
    }

    public static EducationLevel ToEnum(string value)
    {
        return value switch
        {
            "Osnovna skola" => EducationLevel.PrimarySchool,
            "Srednja skola" => EducationLevel.MiddleSchool,
            "Visa skola" => EducationLevel.College,
            "Fakultet" => EducationLevel.College,
            "Master" => EducationLevel.Master,
            "Doktorat" => EducationLevel.Doctorate,
            _ => throw new ArgumentException($"Nepoznat nivo obrazovanja: {value}")
        };
    }
}
