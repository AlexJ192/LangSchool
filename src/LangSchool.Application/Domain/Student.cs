namespace LangSchool.Application.Domain;

public class Student : User
{
    public EducationLevel EducationLevel { get; private set; }
    public int PenaltyPoints { get; private set; }
    public bool IsBlocked { get; private set; }

    public Student(long id, string name, string surname, Gender gender, DateTime dateOfBirth,
        string phoneNumber, string emailAddress, string password, EducationLevel educationLevel, int penaltyPoints, bool isBlocked,bool isDeleted=false)
        : base(id, name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Student,isDeleted)
    {
        EducationLevel = educationLevel;
        PenaltyPoints = penaltyPoints;
        IsBlocked = isBlocked;
    }

    public Student(string name, string surname, Gender gender, DateTime dateOfBirth,
        string phoneNumber, string emailAddress, string password, EducationLevel educationLevel, int penaltyPoints,
        bool isBlocked,bool isDeleted=false)
        : base(name, surname, gender, dateOfBirth, phoneNumber, emailAddress, password, Role.Student,isDeleted)
    {
        EducationLevel = educationLevel;
        PenaltyPoints = penaltyPoints;
        IsBlocked = isBlocked;
    }
}
