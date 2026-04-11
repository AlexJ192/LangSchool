namespace LangSchool.Application.Domain;

public class Student : User
{
    public Student(long id, string name, string surname, Gender gender, DateTime dateOfBirth, 
        string phoneNumber, string emailAddress, string password)
        : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Student)
    {
    }
}
