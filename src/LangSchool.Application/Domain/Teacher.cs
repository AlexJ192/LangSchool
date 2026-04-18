namespace LangSchool.Application.Domain;

public class Teacher : User
{
    public string Language { get; private set; }
    public LanguageLevel LanguageLevel { get; private set; }
    public DateTime DateAdded { get; private set; }
    
    public Teacher(string name, string surname, Gender gender, DateTime dateOfBirth,
        string phoneNumber, string emailAddress, string password, string language, LanguageLevel languageLevel, DateTime dateAdded)
        : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }

    public Teacher(long id, string name, string surname, Gender gender, DateTime dateOfBirth,
        string phoneNumber, string emailAddress, string password, string language, LanguageLevel languageLevel, DateTime dateAdded)
        : base(id, name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }
}
