namespace LangSchool.Application.Domain;

public class Teacher : User
{
    public Teacher(string name, string surname, Gender gender, DateTime dateOfBirth, 
        string phoneNumber, string emailAddress, string password)
        : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
    }
    
    public Teacher(long id, string name, string surname, Gender gender, DateTime dateOfBirth, 
        string phoneNumber, string emailAddress, string password)
        : base(id, name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Teacher)
    {
    }
}
