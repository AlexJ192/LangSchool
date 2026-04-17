namespace LangSchool.Application.Domain;

public enum EducationLevel
{
    PrimarySchool,
    MiddleSchool,
    HighSchool,
    College,
    Master,
    Doctorate
}

public static class EducationLevelHelper
{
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
            _ => throw new ArgumentException($"Unknown education level: {value}")
        };
    }
    
    public static string ToString(this EducationLevel level)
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
}