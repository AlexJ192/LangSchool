namespace LangSchool.Application.Domain;

public enum Gender { Male, Female, Other }
public enum Role { Student, Teacher, Director, Deleted }
public class User
{
    public long Id { get; private set; }
    public string EmailAddress { get; private set; }
    public string Password { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public DateTime BirthDay { get; private set; }
    public Gender Gender { get; private set; }
    public string PhoneNumber { get; private set; }
    public Role Role { get; private set; }
    public List<Post>? Posts { get; private set; }

    public User(string name, string surname, Gender gender, DateTime dateOfBirth, string phoneNumber, string emailAddress, string password, Role role)
    {
        Name = name;
        Surname = surname;
        Gender = gender;
        BirthDay = dateOfBirth;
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
        BirthDay = dateOfBirth;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        Password = password;
        Role = role;
    }
    /*public User(long id, string emailAddress, string password, string name, string surname, DateTime birthDay, Gender gender, string phoneNumber)
    {
        Id = id;
        EmailAddress = emailAddress;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Gender = gender;
        PhoneNumber = phoneNumber;
        Role = Role.Student;
        Posts = null;
    }

    public User(string emailAddress, string password, string name, string surname, DateTime birthDay, Gender gender, string phoneNumber)
    {
        EmailAddress = emailAddress;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Gender = gender;
        PhoneNumber = phoneNumber;
        Role = Role.Student;
        Gender = Gender.Other;
        PhoneNumber = "";
        Posts = null;
    }

    public User(long id, string emailAddress, string password, string name, string surname, DateTime birthDay)
    {
        Id = id;
        EmailAddress = emailAddress;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Role = Role.Student;
        Gender = Gender.Other;
        PhoneNumber = "";
        Posts = null;
    }*/

    public void AddPost(Post post)
    {
        if (Posts == null)
        {
            Posts = new List<Post>();
        }

        Posts.Add(post);
        post.User = this;
    }

    public void Delete()
    {
        Role = Role.Deleted;
    }
}
