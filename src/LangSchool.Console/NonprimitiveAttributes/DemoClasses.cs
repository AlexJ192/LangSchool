namespace LangSchool.Console.NonprimitiveAttributes;

public class DemoTeacher
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
}

public class DemoCourse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationInWeeks { get; set; }
    
    [TableDisplayProperty("FullName")]
    public DemoTeacher? Teacher { get; set; }
}
