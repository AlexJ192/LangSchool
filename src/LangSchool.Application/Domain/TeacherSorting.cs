namespace LangSchool.Application.Domain;

public enum TeacherSortField
{
    Name,
    Surname,
    Gender,
    DateOfBirth,
    PhoneNumber,
    EmailAddress,
    Password,
    Language,
    LanguageLevel,
    DateAdded
}

public class TeacherSorting
{
    public TeacherSortField Field { get; set; }
    public SortDirection Direction { get; set; }
    
    public TeacherSorting(TeacherSortField field, SortDirection direction = SortDirection.Ascending)
    {
        Field = field;
        Direction = direction;
    }
    
    public void Toggle()
    {
        Direction = Direction == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;
    }
}