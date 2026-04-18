namespace LangSchool.Application.Domain;

public enum Gender { Male, Female, Other }
public enum Role { Student, Teacher, Director, Deleted }
public abstract class User
{
    public long Id { get; protected set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public Gender Gender { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public string PhoneNumber { get; private set; }
    public string EmailAddress { get; private set; }
    public string Password { get; private set; }
    public Role Role { get; protected set; }
    

    public User(string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber, string emailAddress, string password, Role role)
    {
        Name = name;
        Surname = surname;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        Password = password;
        Role = role;
    }

    public User(long id, string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber,
        string emailAddress, string password, Role role)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        Password = password;
        Role = role;
    }

    public void MarkAsDeleted()
    {
        Role=Role.Deleted;
    }
}
