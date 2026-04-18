namespace LangSchool.Application.Domain;

public class Teacher : User
{ 
    public string Language { get; private set; }
    public string LanguageLevel { get; private set; }
    public DateTime DateAdded { get; private set; }
    
    public Teacher(string name, string surname, Gender gender, DateTime dateOfBirth, 
        string phoneNumber, string emailAddress, string password, string language, string languageLevel, DateTime dateAdded)
        : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }

    public Teacher(long id, string name, string surname, Gender gender, DateTime dateOfBirth,
        string phoneNumber, string emailAddress, string password, string language, string languageLevel, DateTime dateAdded)
        : base(id, name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
        Language = language;
        LanguageLevel = languageLevel;
        DateAdded = dateAdded;
    }
}
