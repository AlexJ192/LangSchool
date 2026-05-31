namespace LangSchool.Application.Domain;

public enum LanguageLevel
{
    A1, A2, B1, B2, C1, C2
}

public static class LanguageLevelExtensions
{
    public static bool IsHigherOrEqual(this LanguageLevel level, LanguageLevel other)=>(int)level >= (int)other;
    public static bool IsLower(this LanguageLevel level, LanguageLevel other)=>(int)level < (int)other;
    public static LanguageLevel? Next(this LanguageLevel level)=>level == LanguageLevel.C2 ? null : (LanguageLevel)((int)level + 1);
    public static LanguageLevel? Previous(this LanguageLevel level)=>level == LanguageLevel.A1 ? null : (LanguageLevel)((int)level - 1);
    public static string ToDisplayString(this LanguageLevel level)=>level.ToString();
    public static LanguageLevel? Parse(string value)=>Enum.TryParse<LanguageLevel>(value, true, out var result) ? result : null;
    
}