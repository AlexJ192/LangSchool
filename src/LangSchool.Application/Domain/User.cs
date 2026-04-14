namespace LangSchool.Application.Domain;

public class User
{
    public long Id { get; private set; }
    public string Username { get; private set; }
    public string Password { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public DateTime BirthDay { get; private set; }
    public string Gender { get; private set; }
    public string PhoneNumber { get; private set; }
    public int Role { get; private set; }
    public List<Post>? Posts { get; private set; }

    public User(long id, string username, string password, string name, string surname, DateTime birthDay, string gender, string phoneNumber)
    {
        Id = id;
        Username = username;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Gender = gender;
        PhoneNumber = phoneNumber;
        Role = 0;
        Posts = null;
    }
    
    public User(string username, string password, string name, string surname, DateTime birthDay, string gender, string phoneNumber)
    {
        Username = username;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Gender = gender;
        PhoneNumber = phoneNumber;
        Role = 0;
        Gender = "Drugo";
        PhoneNumber = "";
        Posts = null;
    }
    
    public User(long id, string username, string password, string name, string surname, DateTime birthDay)
    {
        Id = id;
        Username = username;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Role = 0;
        Gender = "Drugo";
        PhoneNumber = "";
        Posts = null;
    }

    public void AddPost(Post post)
    {
        if (Posts == null)
        {
            Posts = new List<Post>();
        }

        Posts.Add(post);
        post.User = this;
    }
}
