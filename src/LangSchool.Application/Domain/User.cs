namespace LangSchool.Application.Domain;

public enum Gender { Male, Female, Other }
public enum Role { Student, Teacher, Director }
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
    public bool IsDeleted { get; protected set; }


    public User(string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber, string emailAddress, string password, Role role,bool isDeleted = false)
    {
        Name = name;
        Surname = surname;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        Password = password;
        Role = role;
        IsDeleted = isDeleted;
    }

    public User(long id, string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber,
        string emailAddress, string password, Role role, bool isDeleted = false)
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
        IsDeleted = isDeleted;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
    }

    public void RestoreAccount()
    {
        IsDeleted = false;
    }
}
