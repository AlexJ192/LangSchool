namespace LangSchool.Application.Domain;

public class Student
{
    public long Id { get; private set; }
    public string EducationLevel { get; private set; }
    public int PenaltyPoints { get; private set; }
    public bool IsBlocked { get; private set; }
    public User? User { get; private set; }

    public Student (long id, string educationLevel, int penaltyPoints, bool isBlocked, User user)
    {
        Id = id;
        EducationLevel = educationLevel;
        PenaltyPoints = penaltyPoints;
        IsBlocked = isBlocked;
        User = user;
    }
    public Student (string educationLevel, int penaltyPoints, bool isBlocked, User user)
    {
        EducationLevel = educationLevel;
        PenaltyPoints = penaltyPoints;
        IsBlocked = isBlocked;
        User = user;
    }
}
